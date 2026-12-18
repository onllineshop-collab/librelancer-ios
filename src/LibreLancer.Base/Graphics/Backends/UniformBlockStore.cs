using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Backends;

struct UniformBlock
{
    public int VertexBinding;
    public int FragmentBinding;
    public IntPtr BlockSet;
    public IntPtr BlockCurrent;
    public int VersionSet;
    public int Version;
    public int SizeInBytes;
    public bool ForceUpdate;
}

class UniformBlockStore: IDisposable
{
    public int BlocksSet;
    public ulong[] BlockTags;
    public UniformBlock[] Blocks;
    private NativeBuffer? uniformMemoryBuffer;

    public UniformBlockStore(int count)
    {
        BlockTags = new ulong[count];
        Blocks = new UniformBlock[count];
    }

    public unsafe void CreateStorage()
    {
        int totalSz = 0;
        for (int i = 0; i < Blocks.Length; i++)
        {
            totalSz += Blocks[i].SizeInBytes;
        }
        if (totalSz <= 0)
            return;
        uniformMemoryBuffer = UnsafeHelpers.Allocate(totalSz);
        var uniformMemory = (IntPtr)uniformMemoryBuffer;
        int memStart = 0;
        Unsafe.InitBlockUnaligned((void*)uniformMemory, 0, (uint)totalSz);
        //uniforms
        for (int i = 0; i < Blocks.Length; i++)
        {
            Blocks[i].BlockCurrent = uniformMemory + memStart;
            Blocks[i].BlockSet = Blocks[i].BlockCurrent;
            memStart += Blocks[i].SizeInBytes;
        }
    }

    public unsafe bool UpdateBlock(int index, out int size)
    {
        size = 0;
        if ((BlocksSet & (1 << index)) == 0) //Block does not exist (array)
            return false;
        ref var b = ref Blocks[index];
        if (b.Version == b.VersionSet) // SetUniformBlock<T> not called or no change
            return false;
        b.VersionSet = b.Version;
        size = b.SizeInBytes;
        return true;
    }

    public unsafe void SetUniformBlock<T>(int index, ref T data, bool forceUpdate) where T : unmanaged
    {
        if ((BlocksSet & 1 << index) == 0)
            return;
        ref var b = ref Blocks[index];
        var dst = new Span<byte>((void*)b.BlockCurrent, b.SizeInBytes);
        var src = MemoryMarshal.Cast<T, byte>(MemoryMarshal.CreateSpan(ref data, 1));
        if (!forceUpdate && src.Length <= dst.Length && src.SequenceEqual(dst.Slice(0, src.Length)))
        {
            return;
        }
        if (forceUpdate)
            b.ForceUpdate = true;
        b.Version++;
        if (src.Length > dst.Length)
        {
            src.Slice(0, dst.Length).CopyTo(dst);
        }
        else
        {
            src.CopyTo(dst);
        }
    }

    public bool HasUniformBlock(int index) => index  >= 0 && index <= 31 && (BlocksSet & 1 << index) != 0;

    public ref ulong UniformBlockTag(int index) => ref BlockTags[index];

    public void Dispose()
    {
        uniformMemoryBuffer?.Dispose();
    }
}
