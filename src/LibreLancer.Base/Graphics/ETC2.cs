// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;

namespace LibreLancer.Graphics;

/// <summary>
/// Software decoder for ETC2 RGB8 and ETC2 RGBA8 (EAC alpha) textures. Used as the emulation path on
/// desktop OpenGL implementations without ETC2 support (GL &lt; 4.3 without ARB_ES3_compatibility).
/// OpenGL ES 3.0 devices (including iOS) decode these formats in hardware.
/// The encoder (tools/repack_textures.py) only emits the ETC1-compatible differential and individual
/// modes, which are valid ETC2 RGB8 blocks. Output is BGRA byte order (matching S3TC decompression).
/// </summary>
public static unsafe class ETC2
{
    private static readonly int[,] ModifierTable =
    {
        { 2, 8, -2, -8 },
        { 5, 17, -5, -17 },
        { 9, 29, -9, -29 },
        { 13, 42, -13, -42 },
        { 18, 60, -18, -60 },
        { 24, 80, -24, -80 },
        { 33, 106, -33, -106 },
        { 47, 183, -47, -183 }
    };

    private static readonly int[,] AlphaModifierTable =
    {
        { -3, -6, -9, -15, 2, 5, 8, 14 },
        { -3, -7, -10, -13, 2, 6, 9, 12 },
        { -2, -5, -8, -13, 1, 4, 7, 12 },
        { -2, -4, -6, -13, 1, 3, 5, 12 },
        { -3, -6, -8, -12, 2, 5, 7, 11 },
        { -3, -7, -9, -11, 2, 6, 8, 10 },
        { -4, -7, -8, -11, 3, 6, 7, 10 },
        { -3, -5, -8, -11, 2, 4, 7, 10 },
        { -2, -6, -8, -10, 1, 5, 7, 9 },
        { -2, -5, -8, -10, 1, 4, 7, 9 },
        { -2, -4, -8, -10, 1, 3, 7, 9 },
        { -2, -5, -7, -10, 1, 4, 6, 9 },
        { -3, -4, -7, -10, 2, 3, 6, 9 },
        { -1, -2, -3, -10, 0, 1, 2, 9 },
        { -4, -6, -8, -9, 3, 5, 7, 8 },
        { -3, -5, -7, -9, 2, 4, 6, 8 }
    };

    private static int Expand4(int v) => (v << 4) | v;
    private static int Expand5(int v) => (v << 3) | (v >> 2);
    private static int SignExtend3(int v) => (v & 4) != 0 ? v - 8 : v;
    private static byte Clamp(int v) => (byte)(v < 0 ? 0 : (v > 255 ? 255 : v));

    /// <summary>Decode an ETC2 RGB8 (8 bytes per 4x4 block) image to BGRA8.</summary>
    public static void BlockDecompressImageETC2RGB(int width, int height, ReadOnlySpan<byte> blocks, Span<byte> image)
    {
        DecodeImage(width, height, blocks, image, 8, false);
    }

    /// <summary>Decode an ETC2 RGBA8 / EAC image (16 bytes per 4x4 block) to BGRA8.</summary>
    public static void BlockDecompressImageETC2RGBA(int width, int height, ReadOnlySpan<byte> blocks, Span<byte> image)
    {
        DecodeImage(width, height, blocks, image, 16, true);
    }

    private static void DecodeImage(int width, int height, ReadOnlySpan<byte> blocks, Span<byte> image, int blockBytes, bool hasAlpha)
    {
        int blocksX = (width + 3) / 4;
        int blocksY = (height + 3) / 4;
        fixed (byte* src = blocks)
        fixed (byte* dst = image)
        {
            int offset = 0;
            for (int by = 0; by < blocksY; by++)
            {
                for (int bx = 0; bx < blocksX; bx++)
                {
                    DecodeBlock(src + offset, dst, width * 4, bx * 4, by * 4, width, height, hasAlpha);
                    offset += blockBytes;
                }
            }
        }
    }

    private static ulong ReadBE64(byte* p)
    {
        return ((ulong)p[0] << 56) | ((ulong)p[1] << 48) | ((ulong)p[2] << 40) | ((ulong)p[3] << 32) |
               ((ulong)p[4] << 24) | ((ulong)p[5] << 16) | ((ulong)p[6] << 8) | p[7];
    }

    private static void DecodeBlock(byte* block, byte* dst, int stride, int bx, int by, int width, int height, bool hasAlpha)
    {
        byte alphaBase = 0;
        int alphaMul = 0, alphaTable = 0;
        ulong alphaBits = 0;
        if (hasAlpha)
        {
            alphaBits = ReadBE64(block);
            alphaBase = (byte)(alphaBits >> 56);
            alphaMul = (int)((alphaBits >> 52) & 0xF);
            alphaTable = (int)((alphaBits >> 48) & 0xF);
            block += 8;
        }

        ulong d = ReadBE64(block);
        // Header is bits 63..32, pixel indices bits 31..0
        bool diff = ((d >> 33) & 0x1) != 0;
        bool flip = (d & 0x1) != 0;

        int r0, g0, b0, r1, g1, b1;
        if (diff)
        {
            int qr0 = (int)((d >> 59) & 31);
            int qg0 = (int)((d >> 51) & 31);
            int qb0 = (int)((d >> 43) & 31);
            int dr = SignExtend3((int)((d >> 56) & 7));
            int dg = SignExtend3((int)((d >> 48) & 7));
            int db = SignExtend3((int)((d >> 40) & 7));
            r0 = Expand5(qr0);
            g0 = Expand5(qg0);
            b0 = Expand5(qb0);
            r1 = Expand5(Math.Clamp(qr0 + dr, 0, 31));
            g1 = Expand5(Math.Clamp(qg0 + dg, 0, 31));
            b1 = Expand5(Math.Clamp(qb0 + db, 0, 31));
        }
        else
        {
            r0 = Expand4((int)((d >> 60) & 15));
            r1 = Expand4((int)((d >> 56) & 15));
            g0 = Expand4((int)((d >> 52) & 15));
            g1 = Expand4((int)((d >> 48) & 15));
            b0 = Expand4((int)((d >> 44) & 15));
            b1 = Expand4((int)((d >> 40) & 15));
        }

        int t0 = (int)((d >> 37) & 7);
        int t1 = (int)((d >> 34) & 7);

        // Pixel index bitplanes: bits 16..31 of the index word are the MSBs, bits 0..15 the LSBs.
        // Pixels are stored column-major: pixel k = x * 4 + y.
        uint w = (uint)(d & 0xFFFFFFFF);
        int lo = (int)(w & 0xFFFF);
        int hi = (int)(w >> 16);

        for (int x = 0; x < 4; x++)
        {
            for (int y = 0; y < 4; y++)
            {
                int k = x * 4 + y;
                int ci = ((lo >> k) & 1) | (((hi >> k) & 1) << 1);
                int sub = flip ? (y >> 1) : (x >> 1);
                int tbl = sub == 0 ? t0 : t1;
                int cr = sub == 0 ? r0 : r1;
                int cg = sub == 0 ? g0 : g1;
                int cb = sub == 0 ? b0 : b1;
                int m = ModifierTable[tbl, ci];

                byte a = 255;
                if (hasAlpha)
                {
                    int ai = (int)((alphaBits >> (45 - y * 3 - x * 12)) & 7);
                    a = Clamp(alphaBase + AlphaModifierTable[alphaTable, ai] * alphaMul);
                }

                int px = bx + x;
                int py = by + y;
                if (px >= width || py >= height)
                    continue;
                byte* o = dst + py * stride + px * 4;
                o[0] = Clamp(cb + m); // B
                o[1] = Clamp(cg + m); // G
                o[2] = Clamp(cr + m); // R
                o[3] = a;
            }
        }
    }
}
