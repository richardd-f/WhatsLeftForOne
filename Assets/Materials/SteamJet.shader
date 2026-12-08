Shader "Bunker Escape/Steam Jet"
{
    Properties
    {
        _BaseColor ("Steam Tint and Opacity", Color) = (0.84, 0.88, 0.90, 0.45)
        _FlowSpeed ("Jet Speed", Range(0, 50)) = 15
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _FlowSpeed;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
            };

            float Hash(float2 p)
            {
                float3 h = frac(p.xyx * 0.1031);
                h += dot(h, h.yzx + 33.33);
                return frac((h.x + h.y) * h.z);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x),
                            lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings output;
                output.positionOS = positionOS;
                output.positionCS = TransformObjectToHClip(positionOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float height = saturate(input.positionOS.y * 0.5 + 0.5);
                // Project across the cylinder as seen from the camera to soften both edges.
                float2 view = TransformWorldToObject(GetCameraPositionWS()).xz;
                float2 across = float2(-view.y, view.x) * rsqrt(max(dot(view, view), 0.0001));
                float lateral = 2.0 * dot(input.positionOS.xz, across);
                float travel = height * 4.0 - _Time.y * _FlowSpeed;
                float curl = Noise(float2(lateral * 1.6, travel)) - 0.5;
                float radius = lerp(0.18, 0.80, height);
                float edge = abs(lateral + curl * height * 0.48) / radius;
                float envelope = 1.0 - smoothstep(0.08, 1.0, edge);
                float2 uv = float2(lateral * 4.5 + curl, travel * 1.6);
                float mist = Noise(uv) * 0.7 + Noise(uv * 2.7 + curl) * 0.3;
                float fade = smoothstep(0.0, 0.025, height) * (1.0 - smoothstep(0.63, 1.0, height));
                float density = lerp(0.42, 0.02, height) + smoothstep(0.18, 0.76, mist);
                return half4(_BaseColor.rgb, saturate(_BaseColor.a * envelope * density * fade));
            }
            ENDHLSL
        }
    }
}
