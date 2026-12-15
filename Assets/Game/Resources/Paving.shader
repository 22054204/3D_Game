Shader "Freedom/Paving"
{
 Properties { _Tone ("Tone",Color)=(.29,.316,.348,1) _Tile ("Pavers",Float)=0 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" }
  Pass
  {
    HLSLPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #pragma multi_compile_fog
    #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
    CBUFFER_START(UnityPerMaterial)
    half4 _Tone;
    float _Tile;
    CBUFFER_END
    float4 _Contact;
    float4 _ValleyTime;
    struct Road {float4 pos:SV_POSITION; float3 p:TEXCOORD0; half fog:TEXCOORD1;};
    Road vert(float4 p:POSITION)
    {
        Road o;
        o.p=TransformObjectToWorld(p.xyz);
        o.pos=TransformWorldToHClip(o.p);
        o.fog=ComputeFogFactor(o.pos.z);
        return o;
    }
    float noiseAt(float2 p)
    {
        float3 a=frac(p.xyx*float3(.1031,.117,.1291));
        a+=dot(a,a.yzx+33.33);
        return frac((a.x+a.y)*a.z);
    }
    half4 frag(Road i):SV_Target
    {
        float2 p=i.p.xz;
        float2 uv=p*.66;
        float2 f=frac(uv);
        float2 width=max(fwidth(uv),.002);
        float2 gap=smoothstep(0,width+.012,min(f,1-f));
        half grain=(noiseAt(floor(p*21))-.5)*saturate(1-9*width.x);
        half light=.963+.089*grain+.031*sin(p.x*1.3+cos(p.y))+.028*sin(p.y*2.2);
        light+=_Tile*(.104*noiseAt(floor(uv))-.18*(1-gap.x*gap.y)*saturate(1-5*width.x));
        light*=.69+.31*MainLightRealtimeShadow(TransformWorldToShadowCoord(i.p));
        float2 q=p-_Contact.xy;
        float2 local=float2(dot(q,_Contact.zw)*.56,dot(q,float2(-_Contact.w,_Contact.z)));
        float dist=dot(_Contact.zw,_Contact.zw)>.5 ? dot(local,local)*.55:dot(q,q)*2.6;
        light*=.49+.51*smoothstep(.19,1,dist);
        half3 tone=light*_Tone.rgb*lerp(half3(1,1,1),half3(.19,.26,.44),_ValleyTime.x);
        half sheen=1-saturate(GetWorldSpaceNormalizeViewDir(i.p).y);
        tone=lerp(tone,tone*.62+half3(.086,.124,.175)*sheen*sheen,_ValleyTime.z);
        return half4(MixFog(tone,i.fog),1);
    }
    ENDHLSL
  }
 }
}
