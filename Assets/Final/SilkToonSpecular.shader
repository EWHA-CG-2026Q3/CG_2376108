Shader "Custom/SilkToonSpecular"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.14, 0.24, 0.35, 1)
        _BaseMap ("Base Map", 2D) = "white" {}
        _Steps ("Toon Steps", Range(2, 6)) = 3
        _ShadowTint ("Shadow Tint", Color) = (0.06, 0.10, 0.16, 1)
        _SpecColor ("Specular Color", Color) = (0.65, 0.78, 0.90, 1)
        _SpecThreshold ("Specular Threshold", Range(0.5, 0.99)) = 0.88
        _SpecStrength ("Specular Strength", Range(0.0, 1.5)) = 0.45
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Off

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
                float _Steps;
                float4 _ShadowTint;
                float4 _SpecColor;
                float _SpecThreshold;
                float _SpecStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS);

                OUT.positionCS = posInputs.positionCS;
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.normalWS = normInputs.normalWS;
                OUT.viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN, half facing : VFACE) : SV_Target
            {
                half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                float3 normalWS = normalize(IN.normalWS) * (facing > 0 ? 1.0 : -1.0);
                float3 viewDirWS = normalize(IN.viewDirWS);

                Light mainLight = GetMainLight();
                float3 lightDir = normalize(mainLight.direction);

                float NdotL = saturate(dot(normalWS, lightDir));
                float steppedDiff = floor(NdotL * _Steps) / (_Steps - 1.0);
                steppedDiff = saturate(steppedDiff);

                float3 halfVec = normalize(lightDir + viewDirWS);
                float NdotH = saturate(dot(normalWS, halfVec));
                float toonSpec = smoothstep(_SpecThreshold, _SpecThreshold + 0.03, NdotH) * _SpecStrength;

                float3 shadedBase = lerp(_ShadowTint.rgb, texColor.rgb, steppedDiff);
                float3 ambient = SampleSH(normalWS) * 0.35 * texColor.rgb;
                float3 finalColor = shadedBase * mainLight.color + ambient + (_SpecColor.rgb * toonSpec);

                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
}