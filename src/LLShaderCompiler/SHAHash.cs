using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace LLShaderCompiler;

public record struct SHAHash(ulong A, ulong B, ulong C, ulong D)
{
    public static SHAHash HashFile(string filename)
    {
        using (var src = File.OpenRead(filename))
        {
            byte[] sha = SHA256.HashData(src);
            var hash = MemoryMarshal.Cast<byte, ulong>(sha);
            return new(hash[0], hash[1], hash[2], hash[3]);
        }
    }

    public override string ToString() =>
        $"{A:x16}{B:x16}{C:x16}{D:x16}";
}
