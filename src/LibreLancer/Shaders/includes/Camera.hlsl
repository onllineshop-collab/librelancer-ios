struct CameraStruct
{
    float4x4 View;
    float4x4 Projection;
    float4x4 ViewProjection;
    float3 CameraPosition;
    float __camera_padding;
};

StructuredBuffer<CameraStruct> CameraBuffer : register(t8, TEXTURE_SPACE);

#define Camera (CameraBuffer[0])

