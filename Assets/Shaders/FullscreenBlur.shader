Shader "Hidden/Chronicles/FullscreenBlur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurSize ("Blur Size", Float) = 4
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BlurSize;

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 offset = _MainTex_TexelSize.xy * _BlurSize;
                float2 uv = i.uv;

                fixed4 col = tex2D(_MainTex, uv) * 0.227027;
                col += tex2D(_MainTex, uv + float2(offset.x, 0)) * 0.1945946;
                col += tex2D(_MainTex, uv + float2(-offset.x, 0)) * 0.1945946;
                col += tex2D(_MainTex, uv + float2(0, offset.y)) * 0.1216216;
                col += tex2D(_MainTex, uv + float2(0, -offset.y)) * 0.1216216;
                col += tex2D(_MainTex, uv + offset) * 0.0702703;
                col += tex2D(_MainTex, uv - offset) * 0.0702703;
                col += tex2D(_MainTex, uv + float2(-offset.x, offset.y)) * 0.0702703;
                col += tex2D(_MainTex, uv + float2(offset.x, -offset.y)) * 0.0702703;
                return col;
            }
            ENDCG
        }
    }
}
