Shader "GFC/Eletrica/Papel"
{
    Properties { _MainTex ("Impressao", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Papel noambient novertexlights nolightmap nodynlightmap nometa exclude_path:deferred exclude_path:prepass
        #include "UnityPBSLighting.cginc"

        sampler2D _MainTex;
        half _GfcPreviaEletrica;

        struct Input { float2 uv_MainTex; };

        inline half4 LightingPapel(SurfaceOutputStandard s, half3 viewDir, UnityGI gi)
        {
            gi.light.color *= max(_WorldSpaceLightPos0.w, _GfcPreviaEletrica);
            return LightingStandard(s, viewDir, gi);
        }

        inline void LightingPapel_GI(SurfaceOutputStandard s, UnityGIInput data, inout UnityGI gi)
        {
            gi.light = data.light;
            gi.light.color *= data.atten;
            gi.indirect.diffuse = 0;
            gi.indirect.specular = 0;
        }

        void surf(Input IN, inout SurfaceOutputStandard s)
        {
            s.Albedo = tex2D(_MainTex, IN.uv_MainTex).rgb;
            s.Emission = s.Albedo * (0.4 * _GfcPreviaEletrica);
            s.Smoothness = 0.19;
            s.Occlusion = 1;
            s.Alpha = 1;
        }
        ENDCG
    }
    FallBack Off
}