cbuffer Parameters : register(b3, UNIFORM_SPACE)
{
    float4 RenderTargetMetrics;
}

#define SMAA_CUSTOM_SL
#define SMAA_RT_METRICS RenderTargetMetrics

// Interpret Librelancer feature flags as 2 bit number for preset
#if defined(SMAA_PRESET_B)
    #if defined(SMAA_PRESET_A)
        #define SMAA_PRESET_ULTRA
    #else
        #define SMAA_PRESET_HIGH
    #endif
#else
    #if defined(SMAA_PRESET_A)
        #define SMAA_PRESET_MEDIUM
    #else
        #define SMAA_PRESET_LOW
    #endif
#endif

#define SMAATexture2D(tex) Texture2D tex, SamplerState tex##Sampler
#define SMAATexturePass2D(tex) tex, tex##Sampler
#define SMAASampleLevelZero(tex, coord) tex.SampleLevel(tex##Sampler, coord, 0)
#define SMAASampleLevelZeroPoint(tex, coord) tex.SampleLevel(tex##Sampler, coord, 0)
#define SMAASampleLevelZeroOffset(tex, coord, offset) tex.SampleLevel(tex##Sampler, coord, 0, offset)
#define SMAASample(tex, coord) tex.Sample(tex##Sampler, coord)
#define SMAASamplePoint(tex, coord) tex.Sample(tex##Sampler, coord)
#define SMAASampleOffset(tex, coord, offset) tex.Sample(tex##Sampler, coord, offset)
#define SMAA_FLATTEN [flatten]
#define SMAA_BRANCH [branch]
#define SMAATexture2DMS2(tex) Texture2DMS<float4, 2> tex
#define SMAALoad(tex, pos, sample) tex.Load(pos, sample)
// NOTE: SMAAGather is intentionally not defined. Texture gather (OpImageGather -> textureGather)
// requires GLSL 4.00 / GLSL ES 3.10, but Librelancer's OpenGL backend also targets GLSL ES 3.00
// (OpenGL ES 3.0 on iOS). SMAA.hlsl then uses its portable multi-sample fallback in
// SMAAGatherNeighbours(), which is valid on both desktop GL and OpenGL ES 3.0.
#include "SMAA.hlsl"
