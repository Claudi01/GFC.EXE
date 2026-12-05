Shader "GFC/Eletrica/Aco Naval"
{
    Properties
    {
        [Enum(Antepara,0,Conves,1,Armario,2,Tubo,3,Chapa,4,Flange,5,Painel,6)]
        _Perfil ("Tipo de superficie", Float) = 4
        [Enum(Padrao,0,Borracha,1,AcoAntiderrapante,2,Escada,3,Patamar,4)] _AcabamentoPiso ("Acabamento do piso", Float) = 0
        [Enum(Padrao,0,AnteparasETetos,1,ForroDoTerreo,2)] _AcabamentoCabine ("Acabamento da cabine", Float) = 0
        _Color ("Pintura", Color) = (0.34, 0.39, 0.43, 1)
        _PinturaCorredor ("Pintura dos corredores", Color) = (0.29, 0.35, 0.40, 1)
        _WetColor ("Metal exposto", Color) = (0.09, 0.11, 0.12, 1)
        _Glossiness ("Brilho", Range(0, 1)) = 0.33
        _Metallic ("Metal", Range(0, 1)) = 0.15
        _Oxidation ("Oxidacao", Range(0, 1)) = 0.35
        [ToggleUI] _EsmalteConsole ("Desgaste do esmalte por UV", Float) = 0
        [ToggleUI] _UsaTextura ("Usar textura de pintura", Float) = 0
        _TampaInspecaoA ("Tampa A (centro XZ, semieixos XZ em metros)", Vector) = (0, 0, 0, 0)
        _TampaInspecaoB ("Tampa B (centro XZ, semieixos XZ em metros)", Vector) = (0, 0, 0, 0)
        _ChapaXadrez ("Chapa xadrez (centro XZ, semieixos XZ em metros)", Vector) = (0, 0, 0, 0)
        [HDR] _EmissionColor ("Emissao", Color) = (0, 0, 0, 1)
        _MainTex ("Textura de pintura", 2D) = "white" {}
        _MapaDesgaste ("Desgaste do terreo", 2D) = "black" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Eletrica vertex:Vertice noambient novertexlights nolightmap nodynlightmap nometa exclude_path:deferred exclude_path:prepass fullforwardshadows addshadow
        #include "UnityPBSLighting.cginc"

        half4 _Color, _PinturaCorredor, _WetColor, _EmissionColor;
        half _Perfil, _AcabamentoPiso, _Glossiness, _Metallic, _Oxidation, _EsmalteConsole;
        half _AcabamentoCabine, _UsaTextura;
        half _GfcPreviaEletrica;
        float4 _TampaInspecaoA, _TampaInspecaoB, _ChapaXadrez;
        sampler2D _MainTex, _MapaDesgaste;

        struct Input
        {
            float3 worldPos;
            float3 worldNormal;
            float2 uv_MainTex;
            float2 facesPiso;
            INTERNAL_DATA
        };

        void Vertice(inout appdata_full v, out Input dados)
        {
            UNITY_INITIALIZE_OUTPUT(Input, dados);
            dados.facesPiso = float2(UnityObjectToWorldNormal(v.normal).y, v.normal.x);
        }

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

        float4 DesgasteTerreo(float2 uv, float mapa)
        {
            const float2 margem = float2(16.0 / 1024.0, 16.0 / 512.0);
            float2 bloco = float2(fmod(mapa, 2), floor(mapa / 2));
            uv = lerp(margem, 1 - margem, saturate(uv));
            return tex2D(_MapaDesgaste, (bloco + uv) * float2(0.5, 0.25));
        }

        float2 UvHorizontalTerreo(float2 p)
        {
            return (p - float2(2.0, -40.25)) / float2(20.50, 24.35);
        }

        void AnteparaCorredor(float3 pos, bool lateral, bool teto, inout SurfaceOutputStandard s)
        {
            // Seis mapas distintos para as quatro anteparas externas e as duas fileiras de divisorias.
            float mapa = 6;
            float2 uv = UvHorizontalTerreo(pos.xz);
            if (!teto)
            {
                mapa = 4 + step(11.0, pos.x);
                if (lateral)
                {
                    if (pos.x > 20.8) mapa = 0;
                    else if (pos.x < 3.35) mapa = 1;
                    uv.x = (pos.z + 40.25) / 24.35;
                }
                else
                {
                    if (pos.z > -17.4) mapa = 2;
                    else if (pos.z < -39.25) mapa = 3;
                    uv.x = (pos.x - 1.75) / 20.95;
                }
                uv.y = (pos.y - 0.75) / 6.40;
            }

            // Canais: ferrugem, sujeira, umidade e tinta lascada.
            float4 desgaste = DesgasteTerreo(uv, mapa);
            float ferrugem = smoothstep(0.065, 0.71, desgaste.r);
            float lascas = smoothstep(0.10, 0.65, desgaste.a);
            half3 tinta = _PinturaCorredor.rgb * (1 - desgaste.g * 0.66 - desgaste.b * 0.26);
            half3 oxido = lerp(half3(0.097, 0.045, 0.028), half3(0.265, 0.119, 0.058), saturate(desgaste.r + 0.28 * lascas));
            s.Albedo = lerp(tinta, half3(0.25, 0.25, 0.24), lascas * 0.44);
            s.Albedo = lerp(s.Albedo, oxido, ferrugem * 0.85);
            s.Metallic = lerp(0.11, 0.035, ferrugem);
            s.Smoothness = saturate(0.29 + desgaste.b * 0.19 + lascas * 0.07 - ferrugem * 0.14);
        }

        void AnteparaCabine(float3 pos, float3 normal, bool teto, inout SurfaceOutputStandard s)
        {
            bool lateral = normal.x > normal.z;
            float2 p = teto ? pos.xz : float2(lateral ? pos.z : pos.x, pos.y);
            if (pos.y < 7.04)
            {
                AnteparaCorredor(pos, lateral, teto, s);
                return;
            }

            float2 tamanho = teto ? float2(3.05, 2.42) : float2(3.45, 3.22);
            float2 chapa = p + float2(0.23, 0.19);
            float2 juntas = DistanciaJunta(chapa, tamanho);
            float junta = min(juntas.x, juntas.y);
            float pixel = min(0.02, max(length(ddx(p)), length(ddy(p))));
            float solda = 1 - smoothstep(0.005, 0.014 + pixel * 0.5, junta);
            float pertoDaJunta = 1 - smoothstep(0.025, 0.21, junta);
            float variacao = Noise(floor(chapa / tamanho) * 5.2);
            float grao = lerp(Noise(p * 92), 0.5, smoothstep(0.004, 0.017, pixel));
            float desgaste = smoothstep(0.63, 0.84, Noise(p * 25)) * pertoDaJunta;
            float2 diagonal = float2(p.x + p.y * 0.37, p.y - p.x * 0.37);
            float risco = smoothstep(0.78, 0.94, Noise(diagonal * float2(6, 118))) * smoothstep(0.61, 0.85, Noise(p * 3.1));
            risco *= 1 - smoothstep(0.005, 0.020, pixel);

            s.Albedo = _Color.rgb * (0.90 + 0.12 * variacao + 0.065 * grao + 0.22 * risco);
            s.Albedo = lerp(s.Albedo, _Color.rgb * 0.67, solda * 0.52);
            s.Albedo = lerp(s.Albedo, half3(0.23, 0.205, 0.18), desgaste * 0.20);
            s.Metallic = 0.12;
            s.Smoothness = 0.29;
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

        void BorrachaNaval(float2 p, float pixel, inout SurfaceOutputStandard s, out float2 relevo)
        {
            const float passo = 0.050;
            float2 centro = (frac(p / passo) - 0.5) * passo;
            float raio = length(centro);
            float detalhe = 1 - smoothstep(0.015, 0.045, pixel);
            float aa = min(pixel * 0.45, 0.007);
            float ressalto = (1 - smoothstep(0.015 - aa, 0.017 + aa, raio)) * detalhe;
            float bordo = (smoothstep(0.012, 0.016, raio) - smoothstep(0.016, 0.020, raio)) * detalhe;
            float2 junta = DistanciaJunta(p, float2(3.1, 1.8));
            float emenda = (1 - smoothstep(0.001, 0.005 + pixel, min(junta.x, junta.y))) * (1 - smoothstep(0.004, 0.022, pixel));
            float uso = Noise(p * 1.9);
            float grao = lerp(Noise(p * 125), 0.5, smoothstep(0.002, 0.012, pixel));
            float2 radial = centro / max(raio, 0.0001);
            float chanfro = bordo * dot(radial, float2(0.6, -0.8));

            s.Albedo *= (0.87 + 0.18 * uso + 0.09 * grao) * (1 + 0.49 * ressalto - 0.16 * bordo + 0.36 * chanfro - 0.15 * emenda);
            s.Smoothness += ressalto * 0.04 + uso * 0.03;
            relevo = radial * bordo * 0.32;
        }

        float ContornoRetangular(float2 p, float2 semieixos, float raio)
        {
            float2 d = abs(p) - semieixos + raio;
            return length(max(d, 0)) + min(max(d.x, d.y), 0) - raio;
        }

        void TampaInspecao(float2 p, float pixel, float4 tampa, inout SurfaceOutputStandard s)
        {
            float2 local = p - tampa.xy;
            float borda = ContornoRetangular(local, tampa.zw, 0.048);
            float detalhe = 1 - smoothstep(0.008, 0.035, pixel);
            float encaixe = (1 - smoothstep(0.004, 0.012 + pixel * 0.6, abs(borda))) * max(0.50, detalhe);
            float chanfro = (1 - smoothstep(0.004, 0.013 + pixel * 0.6, abs(borda + 0.017))) * detalhe;
            float interior = 1 - smoothstep(-pixel, pixel, borda);

            float2 puxador = local - float2(0, -tampa.w + 0.14);
            float furo = 1 - smoothstep(-pixel, pixel, ContornoRetangular(puxador, float2(0.092, 0.049), 0.010));
            float barra = 1 - smoothstep(0.009, 0.013 + pixel, abs(puxador.y));
            float parafuso = 1 - smoothstep(0.012, 0.020 + pixel, length(abs(local) - tampa.zw + 0.066));

            s.Albedo *= 1 - 0.16 * interior - 0.70 * encaixe + 0.28 * chanfro;
            s.Albedo = lerp(s.Albedo, _WetColor.rgb * 0.35, furo * (1 - 0.72 * barra));
            s.Albedo = lerp(s.Albedo, _WetColor.rgb * 1.25, parafuso * 0.8);
        }

        float RelevoXadrez(float2 p, float pixel)
        {
            float2 celula = p / 0.077;
            float2 losango = frac(celula) - 0.5;
            losango.x *= 1 - 2 * fmod(abs(floor(celula.x) + floor(celula.y)), 2);
            float relevo = 1 - smoothstep(0.073, 0.125, abs(losango.x - losango.y));
            relevo *= 1 - smoothstep(0.34, 0.51, abs(losango.x + losango.y));
            return relevo * (1 - smoothstep(0.015, 0.060, pixel));
        }

        void AcoAntiderrapante(float2 p, float pixel, inout SurfaceOutputStandard s)
        {
            float grao = lerp(Noise(p * 105), 0.5, smoothstep(0.003, 0.014, pixel));
            float variacao = Noise(p * 1.65);
            float2 direcao = float2(p.x + p.y * 0.41, p.y - p.x * 0.41);
            float riscos = smoothstep(0.76, 0.97, Noise(direcao * float2(10, 122)));
            riscos *= smoothstep(0.53, 0.81, Noise(p * 3.8)) * (1 - smoothstep(0.003, 0.018, pixel));
            float umidade = smoothstep(0.55, 0.86, Noise(p * 0.78) * 0.68 + variacao * 0.32);
            s.Albedo *= (0.86 + 0.16 * variacao + 0.17 * grao + 0.32 * riscos) * (1 - 0.11 * umidade);
            s.Smoothness += 0.17 * umidade + 0.07 * riscos;

            // Acabamentos no plano do piso, medidos em XZ na sala.
            TampaInspecao(p, pixel, _TampaInspecaoA, s);
            TampaInspecao(p, pixel, _TampaInspecaoB, s);

            float2 local = p - _ChapaXadrez.xy;
            float borda = ContornoRetangular(local, _ChapaXadrez.zw, 0.025);
            float chapa = 1 - smoothstep(-pixel, pixel, borda);
            float relevo = RelevoXadrez(local, pixel);
            s.Albedo = lerp(s.Albedo, _WetColor.rgb * (0.86 + 0.91 * relevo + 0.15 * grao), chapa);
            s.Albedo *= 1 - 0.57 * (1 - smoothstep(0.003, 0.010 + pixel, abs(borda)));
            s.Smoothness = lerp(s.Smoothness, 0.33 + 0.08 * relevo, chapa);
            s.Metallic = lerp(s.Metallic, 0.36, chapa);

            float4 desgaste = DesgasteTerreo(UvHorizontalTerreo(p), 7);
            float po = smoothstep(0.10, 0.81, desgaste.g);
            float oxido = smoothstep(0.12, 0.46, desgaste.r);
            s.Albedo = lerp(s.Albedo, s.Albedo * half3(0.38, 0.32, 0.25), po * 0.93);
            s.Albedo = lerp(s.Albedo, half3(0.19, 0.107, 0.060), oxido * 0.57);
            s.Albedo *= 1 - desgaste.b * 0.24;
            s.Albedo += half3(0.033, 0.027, 0.021) * desgaste.a;
            s.Smoothness = clamp(s.Smoothness + desgaste.b * 0.13 - po * 0.27, 0.15, 0.64);
        }

        void ChapaEscada(float2 p, float2 faces, bool patamar, inout SurfaceOutputStandard s)
        {
            bool topo = faces.x > 0.5;
            float pixel = max(0.0001, max(length(ddx(p)), length(ddy(p))));
            float grao = lerp(Noise(p * 95), 0.5, smoothstep(0.004, 0.018, pixel));
            float marca = smoothstep(0.50, 0.83, Noise(p * 3.7));
            float relevo = RelevoXadrez(p, pixel) * (topo ? 1 : 0.38);

            s.Albedo *= (0.88 + 0.12 * grao + 0.08 * marca + 0.56 * relevo) * (patamar ? 0.70 : 1);
            s.Smoothness = (topo ? 0.30 : 0.23) + 0.07 * relevo;
            s.Metallic = 0.24;

            if (!patamar)
            {
                // As UVs do ProBuilder medem em metros os 13 degraus de cada lance.
                float passo = (topo ? 8.0 : 3.0) / 13.0;
                float eixo = topo ? p.x + 4.0 : p.y + 1.5;
                float borda = (ceil(eixo / passo) - eixo / passo) * passo;
                float largura = (topo ? 0.016 : 0.006) + 0.007 * Noise(p * 11);
                float desgaste = 1 - smoothstep(largura, largura + min(pixel, 0.018), borda);
                desgaste *= (0.42 + 0.38 * marca) * (1 - smoothstep(0.02, 0.065, pixel));
                s.Albedo = lerp(s.Albedo, _WetColor.rgb, desgaste);
                s.Smoothness = lerp(s.Smoothness, 0.55, desgaste);
                s.Metallic = lerp(s.Metallic, 0.58, desgaste);
            }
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

        void Esmalte(float2 uv, float2 p, float3 normal, inout SurfaceOutputStandard s)
        {
            float2 margem = min(saturate(uv), 1 - saturate(uv));
            float borda = min(margem.x, margem.y);
            float temUV = step(0.000001, max(fwidth(uv.x), fwidth(uv.y)));
            float tintaLascada = temUV * (1 - smoothstep(0.005, 0.029, borda))
                * smoothstep(0.48, 0.72, Noise(p * 27)) * _Oxidation;

            float2 diagonal = float2(p.x + p.y * 0.27, p.y - p.x * 0.27);
            float risco = smoothstep(0.76, 0.91, Noise(diagonal * float2(7, 171)))
                * smoothstep(0.61, 0.81, Noise(p * 5));
            float umidade = smoothstep(0.71, 0.91, Noise(p * float2(28, 0.8))) * (1 - normal.y);
            umidade *= temUV * (1 - smoothstep(0.06, 0.42, 1 - uv.y));

            s.Albedo *= (0.94 + 0.08 * Noise(p * 2.2) + 0.05 * Noise(p * 62)) * (1 - umidade * 0.12);
            s.Albedo *= 1 - risco * 0.20;
            s.Albedo = lerp(s.Albedo, _WetColor.rgb, tintaLascada);
            s.Metallic = lerp(s.Metallic, 0.34, tintaLascada);
            s.Smoothness = lerp(s.Smoothness, 0.32, tintaLascada);
        }

        void surf(Input IN, inout SurfaceOutputStandard s)
        {
            float3 normal = WorldNormalVector(IN, float3(0, 0, 1));
            float3 n = abs(normal);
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

            bool teto = IN.facesPiso.x < -0.5;
            if (_AcabamentoCabine > 0.5 && (_AcabamentoCabine < 1.5 || teto))
                AnteparaCabine(IN.worldPos, n, teto, s);
            else if (_AcabamentoPiso > 2.5)
            {
                bool patamar = _AcabamentoPiso > 3.5;
                if (IN.facesPiso.x > 0.5 || (!patamar && IN.facesPiso.y > 0.5))
                    ChapaEscada(patamar ? IN.worldPos.xz : IN.uv_MainTex, IN.facesPiso, patamar, s);
                else if (patamar) AnteparaCabine(IN.worldPos, n, teto, s);
                else s.Albedo *= 0.81 + 0.14 * grao;
            }
            else if (_AcabamentoPiso > 0.5)
            {
                if (IN.facesPiso.x > 0.5)
                {
                    float2 piso = IN.worldPos.xz;
                    float pixel = max(0.0001, max(length(ddx(piso)), length(ddy(piso))));
                    if (_AcabamentoPiso < 1.5)
                    {
                        float2 relevo;
                        BorrachaNaval(piso, pixel, s, relevo);
                        float2 tangente = WorldNormalVector(IN, float3(1, 0, 0)).xz;
                        float2 bitangente = WorldNormalVector(IN, float3(0, 1, 0)).xz;
                        s.Normal = normalize(float3(dot(tangente, relevo), dot(bitangente, relevo), 1));
                    }
                    else AcoAntiderrapante(piso, pixel, s);
                }
                else s.Albedo *= 0.88 + 0.12 * grao;
            }
            else if (_Perfil < 0.5) Antepara(face, grao, s);
            else if (_Perfil < 1.5) Conves(p.xz, grao, s);
            else if (_Perfil < 2.5) Armario(IN.uv_MainTex, face, grao, s);
            else if (_Perfil < 3.5 || (_Perfil > 4.5 && _Perfil < 5.5)) Tubo(face, grao, s);
            else if (_Perfil > 5.5 && _EsmalteConsole > 0.5)
            {
                float2 faceContinua = n.x > n.z ? IN.worldPos.zy : IN.worldPos.xy;
                faceContinua = n.y >= max(n.x, n.z) ? IN.worldPos.xz : faceContinua;
                Esmalte(IN.uv_MainTex, faceContinua, n, s);
            }
            else if (_Perfil > 5.5) Painel(face, grao, s);
            else s.Albedo *= 0.92 + grao * 0.12;

            if (_UsaTextura > 0.5)
                s.Albedo *= tex2D(_MainTex, IN.uv_MainTex).rgb;

            // Preenche as sombras apenas na camera da aba Scene do Editor.
            s.Emission += s.Albedo * (0.4 * _GfcPreviaEletrica);
        }
        ENDCG
    }
    FallBack Off
}
