Shader "Custom/URPInvertedHullOutline"
{
    Properties
    {
        [HDR] _OutlineColor ("Outline Color", Color) = (1.0, 0.9, 0.1, 1.0)
        _OutlineWidth ("Outline Width", Range(0.0, 50.0)) = 8.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry+1"
        }

        Pass
        {
            Name "InvertedHullOutline"
            Cull Front
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;

                // Blend radial direction (from object center) with normal so sharp box corners stay sealed
                float3 radialDir = length(input.positionOS.xyz) > 0.0001
                    ? normalize(input.positionOS.xyz)
                    : input.normalOS;

                float3 smoothDirOS = normalize(lerp(input.normalOS, radialDir, 0.75));

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(smoothDirOS);

                float3 normalCS = TransformWorldToHClipDir(normInputs.normalWS);
                float2 offset = normalize(normalCS.xy) * (_OutlineWidth * 0.005) * posInputs.positionCS.w;

                float aspect = _ScreenParams.y / _ScreenParams.x;
                offset.x *= aspect;

                output.positionHCS = posInputs.positionCS;
                output.positionHCS.xy += offset;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(_OutlineColor.rgb, 1.0);
            }
            ENDHLSL
        }
    }
}