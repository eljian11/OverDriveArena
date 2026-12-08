Shader "Custom/URPInvertedHullOutline"
{
    Properties
    {
        [HDR] _OutlineColor ("Outline Color", Color) = (0.25, 0.85, 1.0, 1.0)
        _OutlineWidth ("Outline Width (Pixels)", Range(0.0, 10.0)) = 3.0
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

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                // Project normal into clip space so outline width stays consistent in pixels
                // across both Orthographic and Perspective cameras
                float3 normalCS = TransformWorldToHClipDir(normInputs.normalWS);
                float2 offset = normalize(normalCS.xy) * (_OutlineWidth * 0.001) * posInputs.positionCS.w;

                // Adjust for screen aspect ratio so horizontal and vertical lines have equal thickness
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