#include "includes/Camera.hlsl"
#include "includes/Transforms.hlsl"

struct VSInput
{
    [[vk::location(0)]] float3 position: POSITION;
    [[vk::location(1)]] float4 color: COLOR;
    [[vk::location(12)]] float4 color2: COLOR2;
    [[vk::location(7)]] float3 dimensions: TEXCOORD7;
    [[vk::location(3)]] float2 uv: TEXCOORD0;
};

struct Output
{
    float2 texCoord : TEXCOORD0;
    float4 innerColor : TEXCOORD1;
    float4 outerColor : TEXCOORD2;
    float4 position : SV_Position;
};

Output main(VSInput input)
{
    float4x4 view = Camera.View;

    float3 camForward = float3(view[0][2], view[1][2], view[2][2]);
    float3 flatForward = normalize(float3(camForward.x, 0.0, camForward.z));
    float3 srcRight = cross(float3(0.0, 1.0, 0.0), flatForward);
    float3 srcUp = normalize(cross(camForward, srcRight));

    float3 worldPos = mul(float4(input.position, 1.0), World).xyz;

    float2 dim = input.dimensions.xy;
    float s = sin(input.dimensions.z);
    float c = cos(input.dimensions.z);
    float3 up = c * srcRight - s * srcUp;
    float3 right = s * srcRight + c * srcUp;
    float3 pos = worldPos + (right * dim.x) + (up * dim.y);

    Output output;
    output.position = mul(float4(pos, 1.0), Camera.ViewProjection);
    output.texCoord = input.uv;
    output.innerColor = input.color;
    output.outerColor = input.color2;
    return output;
}
