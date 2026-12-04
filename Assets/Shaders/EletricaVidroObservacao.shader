Shader "GFC/Eletrica/Vidro de Observacao"
{
    Properties
    {
        _Color ("Tonalidade do vidro", Color) = (0.16, 0.29, 0.34, 0.75)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Cull Off

        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Vidro alpha:fade noambient novertexlights nolightmap nodynlightmap nometa exclude_path:deferred exclude_path:prepass
        #include "UnityPBSLighting.cginc"

        half4 _Color;
        half _GfcPreviaEletrica;

        struct Input
        {
            float3 worldPos;
            float3 worldNormal;
            float3 viewDir;
        };

        inline half4 LightingVidro(SurfaceOutputStandardSpecular s, half3 viewDir, UnityGI gi)
        {
            gi.light.color *= max(_WorldSpaceLightPos0.w, _GfcPreviaEletrica);
            return LightingStandardSpecular(s, viewDir, gi);
        }

        inline void LightingVidro_GI(SurfaceOutputStandardSpecular s, UnityGIInput data, inout UnityGI gi)
        {
            gi.light = data.light;
            gi.light.color *= data.atten;
            gi.indirect.diffuse = 0;
            gi.indirect.specular = 0;
        }

        void surf(Input IN, inout SurfaceOutputStandardSpecular s)
        {
            float2 eixoHorizontal = float2(IN.worldNormal.z, -IN.worldNormal.x);
            float coluna = floor(dot(IN.worldPos.xz, eixoHorizontal) * 24);
            float trilha = frac(sin(coluna * 127.1) * 43758.5453);
            float condensacao = smoothstep(0.78, 0.98, trilha)
                * smoothstep(0.25, 0.95, frac(IN.worldPos.y * 0.44 + trilha));
            half reflexoRasante = 1 - abs(dot(normalize(IN.worldNormal), normalize(IN.viewDir)));

            s.Albedo = _Color.rgb * (1 - condensacao * 0.2);
            s.Specular = 0.09;
            s.Smoothness = lerp(0.94, 0.54, condensacao);
            s.Occlusion = 1;
            s.Alpha = saturate(_Color.a + 0.13 * reflexoRasante + condensacao * 0.06);
            s.Emission = s.Albedo * (0.4 * _GfcPreviaEletrica);
        }
        ENDCG
    }
    FallBack Off
}
