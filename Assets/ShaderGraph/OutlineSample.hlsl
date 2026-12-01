#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

void OutlineSample_float2_float2_Texture2D_float(
    float2 UV,
    float2 PixelOffset,
    UNITY_TEXTURE2D(Texture),      // Texture input from Shader Graph
    UNITY_SAMPLER(Texture),        // Sampler automatically created
    out float Mask)
{
    float a0 = tex2D(Texture, UV).a;
    float a1 = tex2D(Texture, UV + float2(PixelOffset.x, 0)).a;
    float a2 = tex2D(Texture, UV - float2(PixelOffset.x, 0)).a;
    float a3 = tex2D(Texture, UV + float2(0, PixelOffset.y)).a;
    float a4 = tex2D(Texture, UV - float2(0, PixelOffset.y)).a;

    Mask = saturate(max(max(a1, a2), max(a3, a4)) - a0);
}