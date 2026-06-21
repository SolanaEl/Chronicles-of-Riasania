Shader "UI/GaussianBlur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _BlurSize ("Blur Size", Range(0, 8)) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            float _BlurSize;
            float4 _ClipRect;

            v2f vert(appdata v)
            {
                v2f o;
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 SampleBlur(float2 uv)
            {
                float2 offset = _MainTex_TexelSize.xy * _BlurSize;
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

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = SampleBlur(i.uv) * i.color;
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                return col;
            }
            ENDCG
        }
    }
}
