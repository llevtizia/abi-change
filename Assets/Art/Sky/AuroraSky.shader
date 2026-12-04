// Cielo notturno d'inverno per URP (Frostlight Village):
// sfumatura blu notte -> foschia di neve all'orizzonte, stelle che brillano, la luna
// (la Directional Light della scena) e un'aurora boreale animata che ondeggia piano.
// Tutto e' calcolato nello shader: nessuna texture.
// Usato da Assets/Art/Sky/Frostlight Sky.mat (Lighting > Environment > Skybox Material).
Shader "ABI/Aurora Sky"
{
    Properties
    {
        [Header(Cielo)]
        _TopColor ("Colore in alto", Color) = (0.03, 0.05, 0.16, 1)
        _HorizonColor ("Colore all'orizzonte (foschia di neve)", Color) = (0.20, 0.27, 0.48, 1)
        _BottomColor ("Colore sotto l'orizzonte", Color) = (0.10, 0.14, 0.30, 1)
        _HorizonSharpness ("Quanto e' stretta la foschia", Range(0.5, 8)) = 2.5

        [Header(Aurora)]
        _AuroraColorLow ("Aurora: colore in basso", Color) = (0.20, 1.00, 0.55, 1)
        _AuroraColorHigh ("Aurora: colore in alto", Color) = (0.55, 0.30, 0.95, 1)
        _AuroraIntensity ("Aurora: intensita'", Range(0, 3)) = 1.2
        _AuroraSpeed ("Aurora: velocita'", Range(0, 2)) = 0.35
        _AuroraHeight ("Aurora: altezza nel cielo", Range(0, 1)) = 0.35

        [Header(Stelle e luna)]
        _StarDensity ("Stelle: densita'", Range(50, 400)) = 180
        _StarAmount ("Stelle: quante (0-1)", Range(0, 1)) = 0.35
        _StarBrightness ("Stelle: luminosita'", Range(0, 3)) = 1.3
        _MoonColor ("Luna: colore", Color) = (0.85, 0.90, 1.00, 1)
        _MoonSize ("Luna: grandezza", Range(0.001, 0.05)) = 0.018
        _MoonGlow ("Luna: alone", Range(0, 1)) = 0.35
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor, _HorizonColor, _BottomColor, _AuroraColorLow, _AuroraColorHigh, _MoonColor;
                half _HorizonSharpness, _AuroraIntensity, _AuroraSpeed, _AuroraHeight;
                half _StarDensity, _StarAmount, _StarBrightness, _MoonSize, _MoonGlow;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.dir = v.positionOS.xyz;
                return o;
            }

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            // Un nastro d'aurora: una linea ondulata nel cielo con i "raggi" verticali.
            float Ribbon(float2 uv, float offset, float t)
            {
                float center = sin(uv.x * 0.45 + t + offset * 2.1) * 1.3 + sin(uv.x * 1.3 - t * 0.7 + offset) * 0.35 + offset;
                float band = exp(-pow((uv.y - center) * 1.8, 2.0));
                float rays = 0.55 + 0.45 * sin(uv.x * 7.0 + sin(uv.x * 2.3 + t) * 2.0 + offset * 5.0);
                return band * rays;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float up = saturate(d.y), down = saturate(-d.y);

                // cielo: blu notte in alto, foschia di neve all'orizzonte
                half3 col = lerp(_HorizonColor.rgb, _TopColor.rgb, pow(up, 1.0 / _HorizonSharpness));
                col = lerp(col, _BottomColor.rgb, saturate(down * 4.0));

                // stelle (piu' rade vicino all'orizzonte, dove c'e' la foschia), con un leggero luccichio
                float3 g = d * _StarDensity;
                float3 id = floor(g);
                float h = Hash(id);
                float star = step(1.0 - _StarAmount * 0.06, h) * saturate(1.0 - length(frac(g) - 0.5) * 3.0);
                star *= 0.6 + 0.4 * sin(_Time.y * (1.5 + h * 3.0) + h * 60.0);
                col += star * _StarBrightness * smoothstep(0.05, 0.35, up);

                // aurora: il cielo viene "proiettato" su un piano alto, cosi' i nastri sembrano lontani
                float t = _Time.y * _AuroraSpeed;
                float2 uv = d.xz / max(d.y + 0.15, 0.05) * 1.2;
                uv.y -= (0.5 - _AuroraHeight) * 4.0;
                float a = Ribbon(uv, 0.0, t) + Ribbon(uv, 1.6, t * 0.8) * 0.7 + Ribbon(uv, -1.4, t * 1.1) * 0.5;
                a *= smoothstep(0.02, 0.18, up) * (1.0 - smoothstep(0.7, 1.0, up));
                half3 auroraCol = lerp(_AuroraColorLow.rgb, _AuroraColorHigh.rgb, saturate(up * 1.6));
                col += auroraCol * a * _AuroraIntensity * 0.5;

                // luna: disco e alone intorno alla Directional Light
                float m = dot(d, _MainLightPosition.xyz);
                col += _MoonColor.rgb * smoothstep(1.0 - _MoonSize * 0.12, 1.0 - _MoonSize * 0.1, m);
                col += _MoonColor.rgb * pow(saturate(m), 60.0) * _MoonGlow;
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
