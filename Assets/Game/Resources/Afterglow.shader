Shader "Freedom/Afterglow"
{
 SubShader
 {
  Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
  Cull Off ZWrite Off
  Pass
  {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float4 _ValleyTime;
   struct Sky { float4 pos:SV_POSITION; float3 dir:TEXCOORD0; };
   Sky vert(float4 p:POSITION)
   {
      Sky o;
      o.pos=TransformObjectToHClip(p.xyz);
      o.dir=p.xyz;
      return o;
   }
   half4 frag(Sky i):SV_Target
   {
      float3 d=normalize(i.dir);
      float y=max(0,d.y);
      half night=_ValleyTime.x;
      float sun=saturate(dot(d,normalize(float3(-.56,.215+.61*_ValleyTime.y,.81))));
      half3 color=lerp(half3(1,.786,.60),half3(.22,.508,.766),smoothstep(0,.52,y));
      color=lerp(color,half3(.08,.226,.508),smoothstep(.46,1,y));
      color+=half3(1,.52,.16)*(.34*pow(sun,12)+.47*pow(sun,180))+smoothstep(.99925,.99945,sun)*half3(1,1,.79);
      half3 daylight=lerp(half3(.81,.914,.992),half3(.125,.465,.81),smoothstep(0,.61,y));
      color=lerp(color,daylight+smoothstep(.9988,.9994,sun),saturate(_ValleyTime.y));
      float2 cell=floor(d.xz/(y+.35)*172);
      half stars=step(.997,frac(sin(dot(cell,float2(14.25,44.82)))*17582.2))*smoothstep(.14,.37,y);
      half moon=smoothstep(.9987,.9991,dot(d,normalize(float3(.48,.52,.78))));
      half3 evening=lerp(half3(.19,.254,.415),half3(.023,.055,.15),smoothstep(0,.7,y));
      color=lerp(color,evening+half3(.77,.85,1)*(stars*.81+moon),night);
      color=lerp(color,lerp(half3(.62,.67,.74),half3(.11,.15,.23),night),_ValleyTime.w*.92);
      float h=.114+.032*sin(17*d.x+8*d.z)+.021*sin(24*d.z-26*d.x)+.007*sin(114*d.x+51*d.z);
      float ridge=.062+.023*sin(12*d.z-17*d.x)+.013*sin(48*d.x-24*d.z)+.006*cos(77*d.z);
      color=lerp(color,half3(.71,.606,.613),smoothstep(0,.004,h-y)*.82);
      color=lerp(color,half3(.465,.487,.546),smoothstep(0,.003,ridge-y)*.82);
      color*=lerp(1,half3(.17,.24,.43),night*(1-smoothstep(h-.004,h+.005,y)));
      #ifndef UNITY_COLORSPACE_GAMMA
         color=SRGBToLinear(color);
      #endif
      return half4(color,1);
   }
   ENDHLSL
  }
 }
}
