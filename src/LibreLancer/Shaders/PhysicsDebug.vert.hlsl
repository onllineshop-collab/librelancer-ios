#include "includes/Camera.hlsl"
#include "includes/Transforms.hlsl"

struct Output
{
    float4 color: TEXCOORD0;
    float4 position: SV_Position;
};

struct VSInput
{
    [[vk::location(0)]] float3 position: POSITION;
#if VERTEX_COLOR
    [[vk::location(1)]] float4 color : COLOR;
#endif
};

cbuffer PhysicsDebugParam : register(b3, UNIFORM_SPACE)
{
    float4 Dc;
};

Output main(VSInput input)
{
    Output output;
    output.position = mul(float4(input.position, 1.0), mul(World, Camera.ViewProjection));
#if VERTEX_COLOR
    output.color = input.color;
#else
    output.color = Dc;
#endif
    return output;
}
