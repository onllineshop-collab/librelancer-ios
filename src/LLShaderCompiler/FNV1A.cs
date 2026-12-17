namespace LLShaderCompiler;

static class FNV1A
{
    public static uint Hash(string s, int startHash = -2128831035)
    {
        uint hash = (uint) startHash;
        for (int i = 0; i < s.Length; i++)
            hash = (hash ^ s[i]) * 16777619;
        return hash;
    }
}
