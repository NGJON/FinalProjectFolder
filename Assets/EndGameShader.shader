Shader "Unlit/EndGameShader"
{
    Properties {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurSize ("Blur Size", Range(0, 10)) = 1
    }
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Transparent" }
        LOD 100

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _BlurSize;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                float2 uv = i.uv;
                fixed4 col = fixed4(0, 0, 0, 0);
                float weightSum = 0.0;
                float blurSize = _BlurSize / _ScreenParams.x;

                // Gaussian blur 
                float weights[5] = {0.2270270270, 0.1945945946, 0.1216216216, 0.0540540541, 0.0162162162};

                for (int x = -2; x <= 2; x++) {
                    float weight = weights[abs(x)];
                    col += tex2D(_MainTex, uv + float2(x * blurSize, 0)) * weight;
                    weightSum += weight;
                }

                for (int y = -2; y <= 2; y++) {
                    float weight = weights[abs(y)];
                    col += tex2D(_MainTex, uv + float2(0, y * blurSize)) * weight;
                    weightSum += weight;
                }

                return col / (weightSum * 2); 
            }
            ENDCG
        }
    }
}