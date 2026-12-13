Shader "Custom/CeladonHalfLambertRim"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.35, 0.58, 0.54, 1)
        _BaseMap ("Base Map", 2D) = "white" {}
        _RimColor ("Rim Color", Color) = (0.85, 0.96, 1.0, 1)
        _RimPower ("Rim Power", Range(0.5, 8.0)) = 3.0
        _RimStrength ("Rim Strength", Range(0.0, 2.0)) = 0.85
        _SpecPower ("Specular Power", Range(4.0, 128.0)) = 32.0
        _SpecStrength ("Specular Strength", Range(0.0, 2.0)) = 0.6
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _BaseMap_ST;
                float4 _RimColor;
                float _RimPower;
                float _RimStrength;
                float _SpecPower;
                float _SpecStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(positionWS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceViewDir(positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                float3 normalWS = normalize(IN.normalWS);
                float3 viewDirWS = normalize(IN.viewDirWS);

                Light mainLight = GetMainLight();
                float3 lightDir = normalize(mainLight.direction);

                float NdotL = dot(normalWS, lightDir);
                float halfLambert = saturate(NdotL * 0.5 + 0.5);
                halfLambert = halfLambert * halfLambert;

                float3 halfVec = normalize(lightDir + viewDirWS);
                float NdotH = saturate(dot(normalWS, halfVec));
                float specular = pow(NdotH, _SpecPower) * _SpecStrength;

                float NdotV = saturate(dot(normalWS, viewDirWS));
                float rim = pow(1.0 - NdotV, _RimPower) * _RimStrength;

                float3 ambient = SampleSH(normalWS) * 0.45;
                float3 lighting = mainLight.color * (halfLambert + specular) + ambient;
                float3 finalColor = texColor.rgb * lighting + (_RimColor.rgb * rim);

                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
}