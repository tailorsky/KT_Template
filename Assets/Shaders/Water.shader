Shader "Custom/Water"
{
    Properties
    {
        _ShallowColor ("Shallow Color", Color) = (0.2, 0.6, 0.8, 0.6)
        _DeepColor ("Deep Color", Color) = (0.0, 0.2, 0.5, 0.9)
        _WaveSpeed ("Wave Speed", Float) = 1.0
        _WaveStrength ("Wave Strength", Float) = 0.1
        _WaveTiling ("Wave Tiling", Float) = 2.0
        _FoamThreshold ("Foam Threshold", Float) = 0.1
        _FoamColor ("Foam Color", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Name "WaterPass"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _DeepColor;
                float _WaveSpeed;
                float _WaveStrength;
                float _WaveTiling;
                float _FoamThreshold;
                float4 _FoamColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float4 screenPos : TEXCOORD2;
            };

            // простой шум через sin
            float WaveNoise(float2 uv, float time)
            {
                float wave1 = sin(uv.x * _WaveTiling + time * _WaveSpeed) * 0.5;
                float wave2 = sin(uv.y * _WaveTiling + time * _WaveSpeed * 0.8) * 0.5;
                float wave3 = sin((uv.x + uv.y) * _WaveTiling * 0.7 + time * _WaveSpeed * 1.2) * 0.5;
                return (wave1 + wave2 + wave3) / 3.0;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                // смещение вершин по волнам
                float wave = WaveNoise(IN.uv, _Time.y);
                IN.positionOS.y += wave * _WaveStrength;

                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
                OUT.uv = IN.uv;
                OUT.screenPos = ComputeScreenPos(OUT.positionCS);

                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                // глубина сцены
                float2 screenUV = IN.screenPos.xy / IN.screenPos.w;
                float sceneDepth = LinearEyeDepth(
                    SampleSceneDepth(screenUV),
                    _ZBufferParams
                );
                float surfaceDepth = IN.screenPos.w;
                float depthDiff = sceneDepth - surfaceDepth;

                // цвет по глубине
                float depthFactor = saturate(depthDiff * 2.0);
                float4 waterColor = lerp(_ShallowColor, _DeepColor, depthFactor);

                // пена на мелководье
                float foam = 1.0 - saturate(depthDiff / _FoamThreshold);
                float foamNoise = WaveNoise(IN.uv * 3.0, _Time.y * 2.0) * 0.5 + 0.5;
                foam *= foamNoise;
                waterColor = lerp(waterColor, _FoamColor, foam * step(0.5, foam));

                // простое освещение
                Light mainLight = GetMainLight();
                float3 normal = float3(0, 1, 0);
                float NdotL = saturate(dot(normal, mainLight.direction));
                waterColor.rgb *= (0.5 + 0.5 * NdotL) * mainLight.color;

                return waterColor;
            }
            ENDHLSL
        }
    }
}