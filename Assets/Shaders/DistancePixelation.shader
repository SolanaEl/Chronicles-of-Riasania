Shader "Hidden/Chronicles/DistancePixelation"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _PixelNear ("Pixel Near", Float) = 18
        _PixelFar ("Pixel Far", Float) = 65
        _MinBlockSize ("Min Block", Float) = 1
        _MaxBlockSize ("Max Block", Float) = 14
        _PixelBlur ("Pixel Blur", Range(0, 1)) = 0.4
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _CameraDepthTexture;
            float4 _MainTex_TexelSize;
            float _PixelNear;
            float _PixelFar;
            float _MinBlockSize;
            float _MaxBlockSize;
            float _PixelBlur;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            bool IsSkyPixel(float rawDepth, float eyeDepth)
            {
                if (rawDepth >= 0.9999)
                    return true;

                return eyeDepth >= _ProjectionParams.z * 0.985;
            }

            float2 QuantizeUv(float2 uv, float blockSize)
            {
                float2 pixelCount = _ScreenParams.xy / max(blockSize, 1.0);
                return (floor(uv * pixelCount) + 0.5) / pixelCount;
            }

            fixed4 SampleSoftPixelated(float2 uv, float blockSize)
            {
                float2 pixelCount = _ScreenParams.xy / max(blockSize, 1.0);
                float2 blockTexel = 1.0 / pixelCount;
                float2 blurOffset = blockTexel * _PixelBlur;

                fixed4 col = tex2D(_MainTex, QuantizeUv(uv, blockSize));
                col += tex2D(_MainTex, QuantizeUv(uv + float2(blurOffset.x, 0.0), blockSize));
                col += tex2D(_MainTex, QuantizeUv(uv + float2(-blurOffset.x, 0.0), blockSize));
                col += tex2D(_MainTex, QuantizeUv(uv + float2(0.0, blurOffset.y), blockSize));
                col += tex2D(_MainTex, QuantizeUv(uv + float2(0.0, -blurOffset.y), blockSize));
                col += tex2D(_MainTex, QuantizeUv(uv + blurOffset, blockSize));
                col += tex2D(_MainTex, QuantizeUv(uv - blurOffset, blockSize));
                col += tex2D(_MainTex, QuantizeUv(uv + float2(blurOffset.x, -blurOffset.y), blockSize));
                col += tex2D(_MainTex, QuantizeUv(uv + float2(-blurOffset.x, blurOffset.y), blockSize));
                return col * 0.1111111;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float rawDepth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv);

                if (IsSkyPixel(rawDepth, LinearEyeDepth(rawDepth)))
                    return tex2D(_MainTex, i.uv);

                float eyeDepth = LinearEyeDepth(rawDepth);

                float range = max(_PixelFar - _PixelNear, 0.001);
                float t = saturate((eyeDepth - _PixelNear) / range);
                t = t * t * (3.0 - 2.0 * t);

                float blockSize = lerp(_MinBlockSize, _MaxBlockSize, t);

                if (blockSize <= 1.01 || _PixelBlur <= 0.001)
                    return tex2D(_MainTex, QuantizeUv(i.uv, blockSize));

                return SampleSoftPixelated(i.uv, blockSize);
            }
            ENDCG
        }
    }

    FallBack Off
}
