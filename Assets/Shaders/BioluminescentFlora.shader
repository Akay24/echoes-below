Shader "EchoesBelow/BioluminescentFlora"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.04, 0.22, 0.26, 1)
        _GlowColor ("Glow Color", Color) = (0.12, 0.95, 0.88, 1)
        _PulseSpeed ("Pulse Speed", Range(0.2, 5.0)) = 1.6
        _SwayAmount ("Sway Amount", Range(0.0, 0.4)) = 0.12
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionHCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 viewDirWS : TEXCOORD1; float2 uv : TEXCOORD2; };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _GlowColor;
                float _PulseSpeed;
                float _SwayAmount;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 pos = IN.positionOS.xyz;
                pos.x += sin(_Time.y * 1.4 + pos.y * 2.2) * _SwayAmount * saturate(pos.y);
                float3 posWS = TransformObjectToWorld(pos);
                OUT.positionHCS = TransformWorldToHClip(posWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = normalize(GetWorldSpaceViewDir(posWS));
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float rim = pow(1.0 - saturate(dot(normalize(IN.normalWS), normalize(IN.viewDirWS))), 2.2);
                float pulse = 0.65 + 0.35 * sin(_Time.y * _PulseSpeed + IN.uv.y * 4.0);
                float3 color = _BaseColor.rgb + _GlowColor.rgb * rim * pulse * 1.6;
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
