Shader "Custom/Legacy/4Textures/Diffuse_NoMTE_Residual"
{
    Properties
    {
        _Control ("Control (RGBA)", 2D) = "red" {}
        _Splat0 ("Layer 1", 2D) = "white" {}
        _Splat1 ("Layer 2", 2D) = "white" {}
        _Splat2 ("Layer 3", 2D) = "white" {}
        _Splat3 ("Layer 4", 2D) = "white" {}
        _Normalize ("Normalize Weights", Float) = 1
        _UseAlphaForLayer4 ("Use Alpha For Layer4 (0=residual,1=alpha)", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Geometry-99" "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Lambert vertex:SplatVert finalcolor:SplatFinalColor finalprepass:SplatFinalPrepass finalgbuffer:SplatFinalGBuffer addshadow fullforwardshadows
        #pragma target 3.0
        #pragma multi_compile_fog

        #include "UnityCG.cginc"

        sampler2D _Control; float4 _Control_ST;
        sampler2D _Splat0;  float4 _Splat0_ST;
        sampler2D _Splat1;  float4 _Splat1_ST;
        sampler2D _Splat2;  float4 _Splat2_ST;
        sampler2D _Splat3;  float4 _Splat3_ST;

        float _Normalize;
        float _UseAlphaForLayer4;

        struct Input {
            float2 tc_Control  : TEXCOORD0;
            float4 tc_Splat01  : TEXCOORD1;
            float4 tc_Splat23  : TEXCOORD2;
            UNITY_FOG_COORDS(3)
        };

        void SplatVert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.tc_Control.xy = TRANSFORM_TEX(v.texcoord, _Control);
            o.tc_Splat01.xy = TRANSFORM_TEX(v.texcoord, _Splat0);
            o.tc_Splat01.zw = TRANSFORM_TEX(v.texcoord, _Splat1);
            o.tc_Splat23.xy = TRANSFORM_TEX(v.texcoord, _Splat2);
            o.tc_Splat23.zw = TRANSFORM_TEX(v.texcoord, _Splat3);
            float4 pos = UnityObjectToClipPos(v.vertex);
            UNITY_TRANSFER_FOG(o, pos);
        }

        fixed4 MixSplat(Input INP)
        {
            half4 s = tex2D(_Control, INP.tc_Control.xy);

            half w0 = s.r;
            half w1 = s.g;
            half w2 = s.b;
            half w3 = (_UseAlphaForLayer4 > 0.5h) ? s.a : saturate(1.0h - (s.r + s.g + s.b));

            if (_Normalize > 0.5h)
            {
                half sum = w0 + w1 + w2 + w3;
                if (sum > 1e-5h)
                {
                    half inv = 1.0h / sum;
                    w0 *= inv; w1 *= inv; w2 *= inv; w3 *= inv;
                }
            }

            fixed4 c = 0;
            c += w0 * tex2D(_Splat0, INP.tc_Splat01.xy);
            c += w1 * tex2D(_Splat1, INP.tc_Splat01.zw);
            c += w2 * tex2D(_Splat2, INP.tc_Splat23.xy);
            c += w3 * tex2D(_Splat3, INP.tc_Splat23.zw);
            return c;
        }

        // các hàm final* để tương đương MTE, giữ fog & prepass
        void SplatFinalColor(Input INP, SurfaceOutput o, inout fixed4 color)
        {
            color *= o.Alpha;
            UNITY_APPLY_FOG(INP.fogCoord, color);
        }
        void SplatFinalPrepass(Input INP, SurfaceOutput o, inout fixed4 normalSpec)
        {
            normalSpec *= o.Alpha;
        }
        void SplatFinalGBuffer(Input INP, SurfaceOutput o,
                               inout half4 diffuse, inout half4 specSmoothness,
                               inout half4 normal, inout half4 emission)
        {
            diffuse.rgb *= o.Alpha;
            specSmoothness *= o.Alpha;
            normal.rgb *= o.Alpha;
            emission *= o.Alpha;
        }

        void surf(Input INP, inout SurfaceOutput o)
        {
            fixed4 mixed = MixSplat(INP);
            o.Albedo = mixed.rgb;
            o.Alpha  = 1;
        }
        ENDCG
    }

    Fallback "Diffuse"
}
