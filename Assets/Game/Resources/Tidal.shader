Shader "Freedom/Tidal"
{
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  Pass
  {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fog
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float4 _Contact, _ValleyTime;
   struct Wave {float4 pos:SV_POSITION; float2 p:TEXCOORD0; half fog:TEXCOORD1;};
   Wave vert(float4 p:POSITION)
   {
     Wave o;
     float3 w=TransformObjectToWorld(p.xyz);
     o.pos=TransformWorldToHClip(w);
     o.p=w.xz;
     o.fog=ComputeFogFactor(o.pos.z);
     return o;
   }
   half4 frag(Wave i):SV_Target
   {
     float t=_Time.y;
     float2 p=i.p;
     float crest=sin(p.x*3.1+p.y*2.7+t*2)+sin(p.y*6.4-t*3.6+sin(p.x*2.3+t));
     float shore=min(8-abs(p.x+228),140-abs(p.y-36));
     float contact=length(p-_Contact.xy);
     half ripple=saturate(1-contact*.27)*sin(contact*12-t*5);
     half3 tint=lerp(half3(.09,.31,.32),half3(.018,.114,.19),smoothstep(.1,4,shore));
     half fresnel=1-saturate(GetWorldSpaceNormalizeViewDir(float3(p.x,.047,p.y)).y);
     half3 sky=lerp(half3(.45,.64,.78),half3(.84,.53,.27),saturate(1-abs(_ValleyTime.y)*2));
     tint=lerp(tint,sky,saturate(.07+.4*fresnel*fresnel+.066*crest+.19*ripple));
     tint+=.25*smoothstep(1.7,1.98,crest)+.22*(1-smoothstep(.03,.46,shore-.12*crest));
     tint*=lerp(half3(1,1,1),half3(.14,.23,.46),_ValleyTime.x);
     return half4(MixFog(tint,i.fog),1);
   }
   ENDHLSL
  }
 }
}
