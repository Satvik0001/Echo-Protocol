Shader "EchoProtocol/Tape End"
{
    Properties
    {
        [HideInInspector] _Fade ("Opacity", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float _Fade;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float shade : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS);
                output.shade = saturate(dot(TransformObjectToWorldNormal(normalOS), normalize(float3(-0.4, 0.8, 0.3))));
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 ink = lerp(float3(0.28, 0.16, 0.65), float3(0.61, 0.47, 0.94), input.shade);
                // Pale as it fades, so the departing figure reads as a spirit rather than a shadow.
                ink = lerp(float3(0.85, 0.8, 1.0), ink, _Fade);
                return half4(ink, 0.6 * _Fade);
            }
            ENDHLSL
        }
    }
}
