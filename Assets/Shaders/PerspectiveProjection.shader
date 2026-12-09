
Shader "Custom/PerspectiveProjection"
{
    Properties
    {
        _UserViewTexture ("Projection Texture", 2D) = "black" {}
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ProjectionPass"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_UserViewTexture);
            SAMPLER(sampler_UserViewTexture);

            CBUFFER_START(UnityPerMaterial)
                float4x4 _UserViewProjection;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionWS =
                    TransformObjectToWorld(input.positionOS.xyz);

                output.positionCS =
                    TransformWorldToHClip(output.positionWS);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                // World space to source camera clip space
                float4 clip = mul(
                    _UserViewProjection,
                    float4(input.positionWS, 1.0)
                );

                // Reject points behind the source camera
                if (clip.w <= 0.00001)
                    return half4(0, 0, 0, 1);

                // Perspective divide
                float3 ndc = clip.xyz / clip.w;

                // Reject points outside the frustum.
                // Uses Unity's CPU projection convention.
                if (any(abs(ndc) > 1.0))
                    return half4(0, 0, 0, 1);

                // Convert NDC to texture coordinates
                float2 uv = ndc.xy * 0.5 + 0.5;

                // Sample the source camera texture
                half4 color = SAMPLE_TEXTURE2D(
                    _UserViewTexture,
                    sampler_UserViewTexture,
                    uv
                );

                return half4(color.rgb, 1.0);
            }

            ENDHLSL
        }
    }
}
