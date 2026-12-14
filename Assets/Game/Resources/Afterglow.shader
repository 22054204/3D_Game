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
      float sun=saturate(dot(d,normalize(float3(-.56,.215,.81))));
      half3 color=lerp(half3(1,.786,.60),half3(.22,.508,.766),smoothstep(0,.52,y));
      color=lerp(color,half3(.08,.226,.508),smoothstep(.46,1,y));
      color+=half3(1,.52,.16)*(.34*pow(sun,12)+.47*pow(sun,180))+smoothstep(.99925,.99945,sun)*half3(1,1,.79);
      float h=.114+.032*sin(17*d.x+8*d.z)+.021*sin(24*d.z-26*d.x)+.007*sin(114*d.x+51*d.z);
      float ridge=.062+.023*sin(12*d.z-17*d.x)+.013*sin(48*d.x-24*d.z)+.006*cos(77*d.z);
      color=lerp(color,half3(.71,.606,.613),smoothstep(0,.004,h-y)*.82);
      color=lerp(color,half3(.465,.487,.546),smoothstep(0,.003,ridge-y)*.82);
      #ifndef UNITY_COLORSPACE_GAMMA
         color=SRGBToLinear(color);
      #endif
      return half4(color,1);
   }
   ENDHLSL
  }
 }
}
