Shader "EchoesBelow/ScannerHighlight"
{
    Properties
    {
        _Color ("Scan Color", Color) = (0.15, 0.92, 1.0, 0.55)
        _LineDensity ("Scanline Density", Range(4.0, 40.0)) = 18.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+20" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha One
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionHCS : SV_POSITION; float3 posWS : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 viewDirWS : TEXCOORD2; };

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _LineDensity;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.posWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(OUT.posWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = normalize(GetWorldSpaceViewDir(OUT.posWS));
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float fresnel = pow(1.0 - saturate(dot(normalize(IN.normalWS), normalize(IN.viewDirWS))), 1.8);
                float lineWave = 0.5 + 0.5 * sin(IN.posWS.y * _LineDensity - _Time.y * 8.0);
                float alpha = _Color.a * (0.35 + 0.65 * fresnel) * lineWave;
                return half4(_Color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
