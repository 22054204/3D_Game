Shader "Freedom/Valley"
{
    Properties { _Paint ("Enamel",Color) = (.09,.48,.78,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Paint;
            CBUFFER_END
            float4 _ValleyTime;
            struct Vertex { float4 pos:POSITION; half3 normal:NORMAL; half4 color:COLOR; };
            struct Pixel { float4 pos:SV_POSITION; half3 tint:COLOR; half fog:TEXCOORD0; };
            Pixel vert(Vertex v)
            {
                Pixel o;
                float3 world=TransformObjectToWorld(v.pos.xyz);
                o.pos=TransformWorldToHClip(world);
                half3 N=TransformObjectToWorldNormal(v.normal);
                half3 L=half3(-.54,.74,-.4);
                half3 V=GetWorldSpaceNormalizeViewDir(world);
                half3 R=reflect(-V,N);
                half3 sky=lerp(half3(.21,.24,.29),half3(.66,.82,.94),smoothstep(-.1,.36,R.y));
                half3 gloss=sky*(.14+.34*pow(1-saturate(dot(V,N)),3)) + pow(saturate(dot(R,L)),24)*half3(.7,.56,.44);
                half3 albedo=v.color.a<.1 ? _Paint.rgb : v.color.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    if(v.color.a>.9) albedo=SRGBToLinear(albedo);
                #endif
                o.tint=albedo*(half3(.59,.65,.74)+.12*N.y+half3(.54,.42,.29)*saturate(dot(N,L)));
                if(v.color.a<.9) o.tint=v.color.a<.1 ? o.tint+gloss : sky*.46+gloss*.69;
                half3 lit=o.tint;
                half emission=v.color.a<.1 ? saturate(max(max(_Paint.r,_Paint.g),_Paint.b)-.72)*2.5 :
                    (v.color.a>.65 && v.color.a<.85 ? 1 : 0);
                o.tint=lerp(lit,lit*half3(.27,.34,.56),_ValleyTime.x);
                o.tint=lerp(o.tint,lit*1.14,saturate(emission)*_ValleyTime.x);
                o.tint*=1-.15*_ValleyTime.z;
                o.fog=ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 frag(Pixel i):SV_Target {return half4(MixFog(i.tint,i.fog),1);}
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
