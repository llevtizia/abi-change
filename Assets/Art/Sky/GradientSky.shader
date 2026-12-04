// Cielo sfumato per URP: colore in alto, a meta', all'orizzonte e sotto l'orizzonte,
// con un alone morbido intorno al sole (la Directional Light della scena).
// Usato da Assets/Art/Sky/ABI Sky.mat (OvergrownStation) e Desert Sky.mat (Valley of Falls).
// Nota: il channel mixer del Volume aggiunge il 10% di rosso a verde e blu, quindi i colori
// caldi qui sono messi con un po' meno verde/blu di come appaiono nel gioco.
Shader "ABI/Gradient Sky"
{
    Properties
    {
        _TopColor ("Colore in alto", Color) = (0.26, 0.52, 0.90, 1)
        _HorizonColor ("Colore all'orizzonte", Color) = (0.80, 0.90, 0.96, 1)
        _MidColor ("Colore a meta' (tra orizzonte e alto)", Color) = (0.53, 0.71, 0.93, 1)
        _MidHeight ("Dove sta il colore a meta'", Range(0.05, 0.95)) = 0.5
        _BottomColor ("Colore sotto l'orizzonte", Color) = (0.36, 0.62, 0.86, 1)
        _HorizonSharpness ("Quanto e' stretta la fascia chiara", Range(0.5, 8)) = 4.5
        _SunColor ("Colore dell'alone del sole", Color) = (1.0, 0.92, 0.75, 1)
        _SunGlow ("Grandezza dell'alone", Range(1, 200)) = 18
        _SunIntensity ("Intensita' dell'alone", Range(0, 2)) = 0.55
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
                half4 _TopColor, _HorizonColor, _MidColor, _BottomColor, _SunColor;
                half _HorizonSharpness, _MidHeight, _SunGlow, _SunIntensity;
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

            half4 frag (Varyings i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float up = saturate(d.y), down = saturate(-d.y);
                // orizzonte -> colore a meta' -> alto (tre colori: evita il grigio tra colori opposti, es. pesca e azzurro)
                float t = pow(up, 1.0 / _HorizonSharpness);
                half3 col = t < _MidHeight
                    ? lerp(_HorizonColor.rgb, _MidColor.rgb, t / _MidHeight)
                    : lerp(_MidColor.rgb, _TopColor.rgb, (t - _MidHeight) / (1.0 - _MidHeight));
                col = lerp(col, _BottomColor.rgb, saturate(down * 4.0));
                float sun = pow(saturate(dot(d, _MainLightPosition.xyz)), _SunGlow);
                col += _SunColor.rgb * sun * _SunIntensity;
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
