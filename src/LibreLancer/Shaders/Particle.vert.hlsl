#include "includes/Camera.hlsl"

cbuffer ParticleParameters : register(b3, UNIFORM_SPACE)
{
    // 0 = basic - no motion blur
    // 1 = basic - motion blur
    // 2 = rect
    // 3 = perp
    int Type;
};

struct Particle
{
    [[vk::location(0)]] float2 corners : TEXCOORD0;
    [[vk::location(1)]] float3 position : TEXCOORD1;
    [[vk::location(2)]] float3 normal : TEXCOORD2;
    [[vk::location(3)]] float rotate : TEXCOORD3;
    [[vk::location(4)]] float4 texCoords : TEXCOORD4;
    [[vk::location(5)]] float2 halfSize : TEXCOORD5;
    [[vk::location(6)]] float4 color : TEXCOORD6;

    int vertexID: SV_VertexID;
};

struct Output
{
    float2 texCoord : TEXCOORD0;
    float4 color : TEXCOORD1;
    float4 position : SV_Position;
};

Output main(Particle particle)
{
    float3 p = particle.position;
    float3 right;
    float3 up;
    float stretchVel;
    float3 toCamera;

    if (Type == 0)
    {
        float4x4 view = Camera.View;
        // Basic
        right = float3(
            view[0][0],
            view[1][0],
            view[2][0]
        );
        up = float3(
            view[0][1],
            view[1][1],
            view[2][1]
        );
    }
    else if (Type == 1)
    {
        //For motion blur the particle is aligned to the velocity vector (here passed via particle.normal) and stretched accordingly, while still being parallel to the screen.
        toCamera = normalize(Camera.CameraPosition - p);
        up=particle.normal;
        right=cross(up,toCamera);

        //TODO: There is probably a simpler and thus better solution instead of using the angle (e.g. projected vector onto screen plane / vector parallel to it)
        float angle = atan2(length(right),dot(up,toCamera));
        float velocity = length(particle.normal);
        stretchVel=velocity*0.03*abs(sin(angle)); //0.03: Chosen by visual inspection of the result

        //Build base vectors using Gram-Schmidt
        right=normalize(right);
        up = normalize(cross(toCamera,right));
        toCamera = normalize(cross(right, up));
    }
    else if (Type == 2)
    {
        // Rect - aligned to the normal
        right = normalize(particle.normal);
        float3 toCamera = normalize(Camera.CameraPosition - p);
        up = cross(toCamera, right);
    }
    else if (Type == 3)
    {
        // Perp
        right = cross(particle.normal, float3(0.0, 1.0, 0.0));
        up = cross(right, particle.normal);
    }

    //float3 positions[4];
    float3 position;
    float3 vUp;
    float3 vRight;

    if (Type == 1) // motion blur vector
    {
        //TODO: Optimize rendering. The way particles are rendered now makes this much more expensive (3 times the cost, since 3 results are not used).

        //Create rotation matrix for particle alignment to the velocity vector
        float3x3 rotmat=float3x3(right, up, toCamera);

        //For motion blur the start of the particle is being stretched to an earlier position depending on the velocity

        float stretchFactor = particle.corners.y < 0 ? -stretchVel : 0;

        float3 corner = float3(
            particle.halfSize.x * particle.corners.x,
            particle.halfSize.y * particle.corners.y + stretchFactor,
            0.0);
        position = p + mul(corner, rotmat);
    }
    else
    {
        float s, c;
        sincos(particle.rotate, s, c);
        vUp = (c * right - s * up) * particle.halfSize.x;
        vRight = (s * right + c * up) * particle.halfSize.y;

        position = p + (vRight * particle.corners.x) + (vUp * particle.corners.y);
    }

    float2 uvs[4] = {
        particle.texCoords.xw,
        particle.texCoords.zw,
        particle.texCoords.xy,
        particle.texCoords.zy
    };

    Output output;
    output.position = mul(float4(position, 1.0), Camera.ViewProjection);
    output.texCoord = uvs[particle.vertexID];
    output.color = particle.color;
    return output;
}
