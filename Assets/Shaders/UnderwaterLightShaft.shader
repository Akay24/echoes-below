Shader "EchoesBelow/UnderwaterLightShaft"
{
    Properties
    {
        _Color ("Shaft Color", Color) = (0.28, 0.78, 0.92, 0.16)
        _FadePower ("Edge Fade Power", Range(0.5, 6.0)) = 2.4
        _Speed ("Shimmer Speed", Range(0.0, 2.0)) = 0.35
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+10" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionHCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 viewDirWS : TEXCOORD2; };

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _FadePower;
                float _Speed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(posWS);
                OUT.uv = IN.uv;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = normalize(GetWorldSpaceViewDir(posWS));
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float verticalFade = smoothstep(0.0, 0.25, IN.uv.y) * smoothstep(1.0, 0.15, IN.uv.y);
                float fresnel = pow(abs(dot(normalize(IN.normalWS), normalize(IN.viewDirWS))), _FadePower);
                float shimmer = 0.8 + 0.2 * sin(IN.uv.y * 12.0 - _Time.y * _Speed * 6.0);
                float alpha = _Color.a * verticalFade * fresnel * shimmer;
                return half4(_Color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
