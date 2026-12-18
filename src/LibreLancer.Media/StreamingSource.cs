// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package.

using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
namespace LibreLancer.Media;

internal class StreamingSource : IDisposable
{
    private const int POOL_BUFFER_SIZE = 8192;
    private bool dataleft;
    private StreamingSound sound;
    private uint ID;
    private bool looping = false;
    private bool playing = false;
    private bool disposed = false;
    public EventHandler? Stopped;
    private MusicPlayer manager;

    // Every chunk gets a fresh OpenAL buffer. Apple's OpenAL refuses alBufferData with
    // AL_INVALID_OPERATION if a buffer name is still attached to a source, and unqueueing from a
    // stopped source is unreliable there, so on cleanup the source is deleted first and the
    // tracked buffers are then freed while detached.
    private readonly List<uint> buffers = new();

    private float _gain = 1f;
    public float Gain
    {
        set
        {
            _gain = value;
            if (playing && ID != 0)
            {
                Al.alSourcef(ID, Al.AL_GAIN, ALUtils.ClampVolume(_gain));
            }
        }
    }

    private string info;
    public StreamingSource(MusicPlayer music, StreamingSound snd, string info)
    {
        manager = music;
        sound = snd;
        this.info = info;
        ID = Al.GenSource();
    }

    private uint CreateBuffer(byte[] data, int length, int format, int frequency)
    {
        var b = Al.GenBuffer();
        if (!Al.BufferData(b, format, data, length, frequency))
        {
            Al.alDeleteBuffers(1, ref b);
            return 0;
        }
        buffers.Add(b);
        return b;
    }

    private void UntrackAndDelete(uint buf)
    {
        if (buf == 0)
            return;
        buffers.Remove(buf);
        Al.alDeleteBuffers(1, ref buf);
    }

    public void Begin(bool looping)
    {
        CheckDisposed();
        this.looping = looping;
        if (playing)
        {
            Cleanup();
        }
        if (ID == 0)
            ID = Al.GenSource();
        dataleft = true;
        playing = true;
        var bytes = ArrayPool<byte>.Shared.Rent(POOL_BUFFER_SIZE);
        for (int i = 0; i < 8; i++) {
            int read = Read(bytes, sound.Data);
            if (read == 0)
            {
                if (looping)
                {
                    sound.Data.Seek(0, SeekOrigin.Begin);
                    read = Read(bytes, sound.Data);
                }
                if (read == 0)
                    break;
            }
            var b = CreateBuffer(bytes, read, sound.Format, sound.Frequency);
            if (b == 0)
            {
                FLLog.Warning("Audio", $"Source {info}: skipping chunk after AL buffer error");
                break;
            }
            Al.alSourceQueueBuffers(ID, 1, ref b);
            if (read < POOL_BUFFER_SIZE)
            {
                if (!looping)
                {
                    dataleft = false;
                    break;
                }
                else
                {
                    sound.Data.Seek(0, SeekOrigin.Begin);
                }
            }
        }
        ArrayPool<byte>.Shared.Return(bytes);
        if (ID != 0)
        {
            Al.alSourcef(ID, Al.AL_GAIN, ALUtils.ClampVolume(_gain));
            Al.alSourcePlay(ID);
        }
    }

    private int Read(byte[] buffer, Stream stream)
    {
        int read = stream.Read(buffer, 0, POOL_BUFFER_SIZE);
        if (read == POOL_BUFFER_SIZE || read == 0 || read % 4 == 0) return read;
        int r2 = stream.Read(buffer, read, read % 4);
        if (r2 != 0) {
            read += r2;
        }
        if (read % 4 != 0)
        {
            FLLog.Warning("Audio", $"Source {info} has unaligned decoding");
            int remainder = read % 4;
            for (int i = 0; i < remainder; i++)
                buffer[read++] = 0;
        }
        return read;
    }

    public bool Update()
    {
        if (disposed || ID == 0 || !playing)
            return false;
        bool hadData = dataleft;
        //Do things
        if (dataleft)
        {
            int processed;
            Al.alGetSourcei(ID, Al.AL_BUFFERS_PROCESSED, out processed);
            var bytes = ArrayPool<byte>.Shared.Rent(POOL_BUFFER_SIZE);
            for (int i = 0; i < processed; i++)
            {
                uint buf = 0;
                Al.alSourceUnqueueBuffers(ID, 1, ref buf);
                int read = Read(bytes, sound.Data);
                if (read == 0 && looping)
                {
                    sound.Data.Seek(0, SeekOrigin.Begin);
                    read = Read(bytes, sound.Data);
                }
                if (read != 0)
                {
                    UntrackAndDelete(buf);
                    var b = CreateBuffer(bytes, read, sound.Format, sound.Frequency);
                    if (b == 0)
                    {
                        FLLog.Warning("Audio", $"Source {info}: chunk dropped after AL buffer error");
                        dataleft = false;
                        break;
                    }
                    Al.alSourceQueueBuffers(ID, 1, ref b);
                    if (read < POOL_BUFFER_SIZE && !looping)
                    {
                        dataleft = false;
                    }
                }
                else
                {
                    UntrackAndDelete(buf);
                    dataleft = false;
                    break;
                }
            }
            ArrayPool<byte>.Shared.Return(bytes);
        }
        //Return buffers
        int val;
        Al.alGetSourcei(ID, Al.AL_SOURCE_STATE, out val);
        if (val != Al.AL_PLAYING && val != Al.AL_PAUSED)
        {
            if (hadData && dataleft)
            {
                FLLog.Warning("Audio", "Buffer underrun");
                Al.alSourcePlay(ID);
            }
            else
            {
                Cleanup();
                return false;
            }
        }
        return true;
    }

    private void Cleanup()
    {
        playing = false;
        dataleft = false;
        if (ID != 0)
        {
            Al.alSourceStopv(1, ref ID);
            Al.alDeleteSources(1, ref ID);
            ID = 0;
        }
        // Source is gone, so every remaining buffer is detached and can be deleted.
        for (int i = 0; i < buffers.Count; i++)
        {
            uint b = buffers[i];
            Al.alDeleteBuffers(1, ref b);
        }
        buffers.Clear();
        sound.Data.Seek(0, SeekOrigin.Begin);
    }


    public void Stop()
    {
        if (!playing) return;
        CheckDisposed();
        Cleanup();
        if (Stopped != null)
            OnStopped();
    }

    private void CheckDisposed()
    {
        if (disposed)
            throw new ObjectDisposedException("StreamingSource");
    }

    public void Dispose()
    {
        if (!disposed)
        {
            Stop();
            if (ID != 0)
            {
                Al.alDeleteSources(1, ref ID);
                ID = 0;
            }
            for (int i = 0; i < buffers.Count; i++)
            {
                uint b = buffers[i];
                Al.alDeleteBuffers(1, ref b);
            }
            buffers.Clear();
            playing = false;
            sound.Dispose();
            disposed = true;
        }
        else
            FLLog.Error("StreamingSource", "Trying to dispose several times");
    }

    internal void OnStopped()
    {
        Stopped?.Invoke(this, EventArgs.Empty);
    }
}
