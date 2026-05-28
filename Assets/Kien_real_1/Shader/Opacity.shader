Shader "Custom/OpacityMap_Inverted"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _OpacityMap ("Opacity (White=Transparent, Black=Opaque)", 2D) = "white" {}
        _OpacityStrength ("Opacity Strength", Range(0,1)) = 1
        [Toggle(_ALPHACLIP_ON)] _AlphaClip ("Alpha Clip", Float) = 1 // Đặt mặc định là 1 (Bật)
        _Cutoff ("Clip Threshold", Range(0,1)) = 0 // Đặt mặc định là 0
    }

    SubShader
    {
        // 1. Thay đổi Queue và RenderType sang AlphaTest/Opaque
        Tags { "Queue"="AlphaTest" "RenderType"="Opaque" } 
        LOD 200

        // 2. Xóa Blend và ZWrite Off. Vật liệu Alpha Clip KHÔNG cần Blend.
        // ZWrite sẽ mặc định là ON cho vật thể Opaque/AlphaTest.

        CGPROGRAM
        // 3. Thay đổi alpha:fade thành alpha:clip
        #pragma surface surf Standard fullforwardshadows alpha:clip 
        #pragma target 3.0
        #pragma shader_feature_local _ALPHACLIP_ON

        sampler2D _MainTex;
        sampler2D _OpacityMap;
        fixed4 _Color;
        half _OpacityStrength;
        half _Cutoff;

        struct Input {
            float2 uv_MainTex;
            float2 uv_OpacityMap;
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;

            // Lấy kênh R của opacity map và đảo ngược
            float opacity = 1.0 - tex2D(_OpacityMap, IN.uv_OpacityMap).r;

            // Trộn alpha của main tex với opacity map
            c.a = saturate(lerp(c.a, opacity, _OpacityStrength));

            o.Albedo = c.rgb;
            o.Alpha  = c.a;

            #if _ALPHACLIP_ON
                // Vẫn giữ clip để cắt bỏ các pixel có Alpha thấp hơn Cutoff
                clip(o.Alpha - _Cutoff); 
            #endif
        }
        ENDCG
    }

    // Fallback cần được đổi sang loại hỗ trợ cutout
    Fallback "Transparent/Cutout/VertexLit" 
}