cbuffer Parameters : register(b3, UNIFORM_SPACE)
{
    float4 Color;
}
#if CLEAR_DEPTH
struct Output
{
    float4 Color : SV_Target0;
    float Depth: SV_Depth;
};

Output main()
{
    Output o;
    o.Color = Color;
    o.Depth = 1.0;
    return o;
}
#else
float4 main() : SV_Target0
{
    return Color;
}
#endif
