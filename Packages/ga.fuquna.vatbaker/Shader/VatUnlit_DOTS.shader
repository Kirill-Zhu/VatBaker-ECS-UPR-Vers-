Shader "VatBaker/VatUnlit_DOTS"
{
    Properties
    {
        _MainTex ("MainTex", 2D) = "white" {}
        _AnimationTimeOffset("AnimationTimeOffset", float) = 0.0
        _VatPositionTex ("VatPositionTex", 2D) = "white" {}
        _VatAnimFps("VatAnimFps", float) = 5.0
        _VatAnimLength("VatAnimLength", float) = 5.0
    }
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "RenderPipeline" = "UniversalPipeline" 
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma target 4.5
            #pragma multi_compile_instancing
            #pragma multi_compile _ DOTS_INSTANCING_ON

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            TEXTURE2D(_VatPositionTex);
            SAMPLER(sampler_VatPositionTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float _AnimationTimeOffset;
                float _VatAnimFps;
                float _VatAnimLength;
            CBUFFER_END

            #ifdef DOTS_INSTANCING_ON
                UNITY_DOTS_INSTANCING_START(MaterialPropertyMetadata)
                    UNITY_DOTS_INSTANCED_PROP(float, _AnimationTimeOffset)
                UNITY_DOTS_INSTANCING_END(MaterialPropertyMetadata)

                #define _AnimationTimeOffset UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float, _AnimationTimeOffset)
            #endif

            float CalcVatAnimationTime(float time)
            {
                return fmod(abs(time), _VatAnimLength);
            }

            float3 GetVatPosition(uint vertexId, float animTime)
            {
                // Получаем ширину и высоту текстуры напрямую в шейдере без _TexelSize
                uint texWidth, texHeight;
                _VatPositionTex.GetDimensions(texWidth, texHeight);

                float u = (vertexId + 0.5) / (float)texWidth;
                float v = (animTime * _VatAnimFps + 0.5) / (float)texHeight;
                
                return SAMPLE_TEXTURE2D_LOD(_VatPositionTex, sampler_VatPositionTex, float2(u, v), 0).xyz;
            }

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                uint vertexID : SV_VertexID;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                float animTime = CalcVatAnimationTime(_Time.y + _AnimationTimeOffset);
                float3 pos = GetVatPosition(input.vertexID, animTime);

                output.positionCS = TransformObjectToHClip(pos);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                return col;
            }
            ENDHLSL
        }
    }
}