using System;
namespace LibreLancer;

internal unsafe class FNV1A
{
    public static int Hash(IntPtr input, int sz, int startHash = -2128831035)
    {
        var bytes = (byte*) input;
        unchecked
        {
            uint hash = (uint) startHash;
            for (int i = 0; i < sz; i++)
                hash = (hash ^ bytes[i]) * 16777619;
            return (int) hash;
        }
    }

    public static int Hash(ReadOnlySpan<byte> bytes)
    {
        uint hash = unchecked((uint)-2128831035);
        for (int i = 0; i < bytes.Length; i++)
            hash = (hash ^ bytes[i]) * 16777619;
        return unchecked((int) hash);
    }

    public static int Hash(string s, int startHash = -2128831035)
    {
        uint hash = (uint) startHash;
        for (int i = 0; i < s.Length; i++)
            hash = (hash ^ s[i]) * 16777619;
        return (int) hash;
    }
}
