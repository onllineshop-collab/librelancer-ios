// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package.

using System;
using System.Buffers;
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
    public EventHandler? Stopped;
    private MusicPlayer manager;

    private float _gain = 1f;
    public float Gain
    {
        set
        {
            _gain = value;
            if (playing)
            {
                Al.alSourcef(ID, Al.AL_GAIN, ALUtils.ClampVolume(_gain));
            }
        }
    }

    private string info;
    public StreamingSource(MusicPlayer music, StreamingSound snd, uint id, string info)
    {
        ID = id;
        manager = music;
        sound = snd;
        this.info = info;
    }

    // Apple's OpenAL rejects alBufferData with AL_INVALID_OPERATION if a buffer name is still
    // attached to any source (even if it was dequeued by us).  A shared pool therefore ends up
    // re-issuing attached names and the stream stalls forever.  Generate a fresh buffer for
    // every chunk and delete it once it has been played; buffer creation is cheap compared to
    // decoding a chunk.
    private static uint CreateBuffer(byte[] data, int length, int format, int frequency)
    {
        var b = Al.GenBuffer();
        if (!Al.BufferData(b, format, data, length, frequency))
        {
            Al.alDeleteBuffers(1, ref b);
            return 0;
        }
        return b;
    }

    public void Begin(bool looping)
    {
        CheckDisposed();
        this.looping = looping;
        if (playing)
        {
            Cleanup();
        }
        else
        {
            DrainSource();
        }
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
        Al.alSourcef(ID, Al.AL_GAIN, ALUtils.ClampVolume(_gain));
        Al.alSourcePlay(ID);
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

    private static void DeleteBuffer(uint buf)
    {
        if (buf != 0)
            Al.alDeleteBuffers(1, ref buf);
    }

    public bool Update()
    {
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
                    // The old chunk is finished: delete it before creating a new buffer.
                    DeleteBuffer(buf);
                    var b = CreateBuffer(bytes, read, sound.Format, sound.Frequency);
                    if (b == 0)
                    {
                        FLLog.Warning("Audio", $"Source {info}: chunk dropped after AL buffer error");
                        dataleft = false;
                        break;
                    }
                    Al.alSourceQueueBuffers(ID, 1, ref b);
                    if (read < POOL_BUFFER_SIZE)
                    {
                        if (!looping)
                        {
                            dataleft = false;
                        }
                    }
                }
                else
                {
                    DeleteBuffer(buf);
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

    // Remove any buffers still attached to this source, regardless of state.  Used both on
    // cleanup and before starting a new stream on a recycled source id.
    private void DrainSource()
    {
        Al.alSourceStopv(1, ref ID);
        int queued = 0;
        Al.alGetSourcei(ID, Al.AL_BUFFERS_QUEUED, out queued);
        for (int i = 0; i < queued; i++)
        {
            uint buf = 0;
            Al.alSourceUnqueueBuffers(ID, 1, ref buf);
            DeleteBuffer(buf);
        }
    }

    private void Cleanup()
    {
        playing = false;
        DrainSource();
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
        if (ID == uint.MaxValue)
            throw new ObjectDisposedException("StreamingSource");
    }

    public void Dispose()
    {
        if (ID != uint.MaxValue)
        {
            Stop();
            sound.Dispose();
            ID = uint.MaxValue;
        }
        else
            FLLog.Error("StreamingSource", "Trying to dispose several times");
    }

    internal void OnStopped()
    {
        Stopped?.Invoke(this, EventArgs.Empty);
    }
}
