Shader "Freedom/SoftSmoke"
{
 Properties { _Tint ("Tint", Color) = (1,1,1,1) }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  Pass
  {
    ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
    HLSLPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    CBUFFER_START(UnityPerMaterial)
    half4 _Tint;
    CBUFFER_END
    struct v { float4 pos:POSITION; float2 uv:TEXCOORD0; half4 col:COLOR; };
    struct f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 col:COLOR; };
    f vert(v i)
    {
        f o;
        o.pos=TransformObjectToHClip(i.pos.xyz);
        o.uv=i.uv*2-1;
        o.col=i.col*_Tint;
        return o;
    }
    half4 frag(f i):SV_Target
    {
        half r=saturate(1-dot(i.uv,i.uv));
        return half4(i.col.rgb,i.col.a*r*r);
    }
    ENDHLSL
  }
 }
}
