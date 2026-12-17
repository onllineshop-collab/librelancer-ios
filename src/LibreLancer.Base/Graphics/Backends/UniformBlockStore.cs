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
            // staging + actual
            totalSz += Blocks[i].SizeInBytes * 2;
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
            Blocks[i].BlockSet = uniformMemory + memStart;
            Blocks[i].BlockCurrent = uniformMemory + memStart + Blocks[i].SizeInBytes;
            memStart += Blocks[i].SizeInBytes * 2;
        }
    }

    public unsafe bool UpdateBlock(int index, out int size)
    {
        size = 0;
        if ((BlocksSet & (1 << index)) == 0) //Block does not exist (array)
            return false;
        ref var b = ref Blocks[index];
        if (!b.ForceUpdate && b.Version == b.VersionSet) // SetUniformBlock<T> not called
            return false;
        b.VersionSet = b.Version;
        size = b.SizeInBytes;
        var blockSet = new Span<byte>((void*)b.BlockSet, size);
        var blockCurrent = new Span<byte>((void*)b.BlockCurrent, size);
        if (!b.ForceUpdate && blockSet.SequenceEqual(blockCurrent))
            return false;
        b.ForceUpdate = false;
        blockCurrent.CopyTo(blockSet);
        return true;
    }

    public unsafe void SetUniformBlock<T>(int index, ref T data, bool forceUpdate) where T : unmanaged
    {
        if ((BlocksSet & 1 << index) == 0)
            return;
        var dst = new Span<byte>((void*)Blocks[index].BlockCurrent, Blocks[index].SizeInBytes);
        var src = MemoryMarshal.Cast<T, byte>(MemoryMarshal.CreateSpan(ref data, 1));
        if (forceUpdate)
        {
            Blocks[index].ForceUpdate = true;
        }
        Blocks[index].Version++;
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
