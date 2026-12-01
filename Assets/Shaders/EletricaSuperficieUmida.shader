Shader "GFC/Eletrica/Aco Naval"
{
    Properties
    {
        [Enum(Antepara,0,Conves,1,Armario,2,Tubo,3,Chapa,4,Flange,5,Painel,6)]
        _Perfil ("Tipo de superficie", Float) = 4
        _Color ("Pintura", Color) = (0.34, 0.39, 0.43, 1)
        _WetColor ("Metal exposto", Color) = (0.09, 0.11, 0.12, 1)
        _Glossiness ("Brilho", Range(0, 1)) = 0.33
        _Metallic ("Metal", Range(0, 1)) = 0.15
        _Oxidation ("Oxidacao", Range(0, 1)) = 0.35
        [HDR] _EmissionColor ("Emissao", Color) = (0, 0, 0, 1)
        [HideInInspector] _MainTex ("UV", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Eletrica noambient novertexlights nolightmap nodynlightmap nometa exclude_path:deferred exclude_path:prepass fullforwardshadows addshadow
        #include "UnityPBSLighting.cginc"

        half4 _Color, _WetColor, _EmissionColor;
        half _Perfil, _Glossiness, _Metallic, _Oxidation;
        half _GfcPreviaEletrica;

        struct Input
        {
            float3 worldPos;
            float3 worldNormal;
            float2 uv_MainTex;
        };

        inline half4 LightingEletrica(SurfaceOutputStandard s, half3 viewDir, UnityGI gi)
        {
            // A cabine recebe luzes locais e a lanterna, sem luz direcional externa.
            gi.light.color *= max(_WorldSpaceLightPos0.w, _GfcPreviaEletrica);
            return LightingStandard(s, viewDir, gi);
        }

        inline void LightingEletrica_GI(SurfaceOutputStandard s, UnityGIInput data, inout UnityGI gi)
        {
            gi.light = data.light;
            gi.light.color *= data.atten;
            gi.indirect.diffuse = 0;
            gi.indirect.specular = 0;
        }

        float Noise(float2 p)
        {
            float2 i = floor(p);
            float2 f = frac(p);
            f = f * f * (3.0 - 2.0 * f);
            float h = dot(i, float2(127.1, 311.7));
            float4 v = frac(sin(h + float4(0, 127.1, 311.7, 438.8)) * 43758.5453);
            return lerp(lerp(v.x, v.y, f.x), lerp(v.z, v.w, f.x), f.y);
        }

        float2 DistanciaJunta(float2 pos, float2 tamanho)
        {
            return (0.5 - abs(frac(pos / tamanho) - 0.5)) * tamanho;
        }

        void Antepara(float2 p, float grao, inout SurfaceOutputStandard s)
        {
            const float2 painel = float2(2.35, 1.48);
            float2 d = DistanciaJunta(p, painel);
            float distancia = min(d.x, d.y);
            float margem = fwidth(distancia);
            float solda = 1 - smoothstep(0.009, 0.022 + margem, distancia);
            float cordao = Noise(float2(p.x + p.y, distancia * 18) * 54);
            float chapa = Noise(floor(p / painel) * 7.7);
            float desgaste = Noise(p * 14) * (1 - smoothstep(0.013, 0.075, distancia));
            float condensacao = smoothstep(0.71, 0.90, Noise(float2(p.x * 31, p.y * 0.64)));
            condensacao *= 1 - smoothstep(0.15, 1.1, painel.y - frac(p.y / painel.y) * painel.y);

            s.Albedo *= (0.87 + 0.22 * chapa + 0.09 * grao) * (1 - condensacao * 0.24);
            s.Albedo = lerp(s.Albedo, _WetColor.rgb, desgaste * 0.72);
            s.Albedo = lerp(s.Albedo, _WetColor.rgb * (1.45 + 0.85 * cordao), solda * 0.87);
            s.Smoothness = max(s.Smoothness, condensacao * 0.61);
            s.Metallic = lerp(s.Metallic, 0.29, solda);
        }

        void Conves(float2 p, float grao, inout SurfaceOutputStandard s)
        {
            float2 d = DistanciaJunta(p, float2(1.60, 1.24));
            float junta = 1 - smoothstep(0.006, 0.018 + fwidth(min(d.x, d.y)), min(d.x, d.y));
            float mancha = Noise(p * 0.93) * 0.68 + Noise(p * 2.67) * 0.32;
            float poca = smoothstep(0.64, 0.77, mancha) * smoothstep(0.008, 0.045, min(d.x, d.y));
            float2 celula = p * 11;
            float2 pegada = frac(celula) - 0.5;
            pegada.x *= 1 - 2 * fmod(abs(floor(celula.x) + floor(celula.y)), 2);
            float ressalto = (1 - smoothstep(0.035, 0.097, abs(pegada.x - pegada.y)))
                * (1 - smoothstep(0.20, 0.39, abs(pegada.x + pegada.y)));
            ressalto *= (1 - smoothstep(0.035, 0.22, d.x)) * (1 - poca);

            s.Albedo *= 0.85 + grao * 0.17 + ressalto * 0.36;
            s.Albedo = lerp(s.Albedo, _WetColor.rgb * 0.56, max(poca * 0.87, junta * 0.90));
            s.Smoothness = lerp(s.Smoothness, 0.90, poca * 0.90);
            s.Metallic = lerp(s.Metallic, 0.03, poca);
        }

        void Armario(float2 uv, float2 p, float grao, inout SurfaceOutputStandard s)
        {
            float2 f = frac(uv);
            float2 d = min(f, 1 - f);
            float borda = 1 - smoothstep(0.017, 0.082, min(d.x, d.y));
            float lasca = borda * smoothstep(0.51, 0.71, Noise(p * 18)) * _Oxidation;
            float oxidado = saturate(Noise(p * 8.2) * 1.8 - 0.43);
            s.Albedo *= 0.91 + grao * 0.10;
            s.Albedo = lerp(s.Albedo, lerp(_WetColor.rgb, half3(0.32, 0.13, 0.055), oxidado), lasca);
            s.Metallic = lerp(s.Metallic, 0.37, lasca);
        }

        void Tubo(float2 p, float grao, inout SurfaceOutputStandard s)
        {
            float patina = smoothstep(0.44, 0.78, Noise(p * 8.7) * 0.76 + grao * 0.24) * _Oxidation;
            s.Albedo *= lerp(0.79, 1.08, grao);
            s.Albedo = lerp(s.Albedo, _WetColor.rgb, patina);
            s.Metallic = lerp(s.Metallic, 0.04, patina);
            s.Smoothness = lerp(s.Smoothness, 0.16, patina);
        }

        void Painel(float2 p, float grao, inout SurfaceOutputStandard s)
        {
            const float2 modulo = float2(1.34, 0.58);
            float2 junta = DistanciaJunta(p, modulo);
            float borda = min(junta.x, junta.y);
            float fresta = 1 - smoothstep(0.006, 0.015, borda);
            float lascas = (1 - smoothstep(0.012, 0.082, borda))
                * smoothstep(0.61, 0.83, Noise(p * 20)) * _Oxidation;
            float parafuso = 1 - smoothstep(0.017, 0.029, length(junta - 0.053));
            float escovado = Noise(float2(p.x * 8, p.y * 160));

            s.Albedo *= 0.85 + 0.12 * Noise(floor(p / modulo)) + 0.06 * grao + 0.14 * escovado;
            s.Albedo = lerp(s.Albedo, _WetColor.rgb, max(lascas, parafuso * 0.8));
            s.Albedo *= 1 - fresta * 0.65;
            s.Smoothness = lerp(s.Smoothness, 0.55, parafuso);
        }

        void surf(Input IN, inout SurfaceOutputStandard s)
        {
            float3 n = abs(IN.worldNormal);
            float3 p = floor(IN.worldPos * 56) / 56;
            float2 face = n.x > n.z ? p.zy : p.xy;
            face = n.y >= max(n.x, n.z) ? p.xz : face;
            float grao = Noise(face * 28);

            s.Albedo = _Color.rgb;
            s.Metallic = _Metallic;
            s.Smoothness = _Glossiness;
            s.Occlusion = 1;
            s.Emission = _EmissionColor.rgb;
            s.Alpha = 1;

            if (_Perfil < 0.5) Antepara(face, grao, s);
            else if (_Perfil < 1.5) Conves(p.xz, grao, s);
            else if (_Perfil < 2.5) Armario(IN.uv_MainTex, face, grao, s);
            else if (_Perfil < 3.5 || (_Perfil > 4.5 && _Perfil < 5.5)) Tubo(face, grao, s);
            else if (_Perfil > 5.5) Painel(face, grao, s);
            else s.Albedo *= 0.92 + grao * 0.12;

            // Preenche as sombras apenas na camera da aba Scene do Editor.
            s.Emission += s.Albedo * (0.4 * _GfcPreviaEletrica);
        }
        ENDCG
    }
    FallBack Off
}
