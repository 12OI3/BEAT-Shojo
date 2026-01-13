// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Sprites/Outline"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite Texture", 2D) = "white" {}
        _Color("Tint", Color) = (1,1,1,1)
        [MaterialToggle] PixelSnap("Pixel snap", Float) = 0

        _Outline("Outline", Float) = 0
        _OutlineColor("Outline Color", Color) = (1,1,1,1)
        _OutlineSize("Outline Size", Float) = 3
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
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile _ PIXELSNAP_ON
            #pragma shader_feature ETC1_EXTERNAL_ALPHA
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            fixed4 _Color;
            float _Outline;
            fixed4 _OutlineColor;
            float _OutlineSize;   // 用 float 而不是 int

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;

                #ifdef PIXELSNAP_ON
                OUT.vertex = UnityPixelSnap(OUT.vertex);
                #endif

                return OUT;
            }

            sampler2D _MainTex;
            sampler2D _AlphaTex;
            float4 _MainTex_TexelSize;

            fixed4 SampleSpriteTexture(float2 uv)
            {
                fixed4 color = tex2D(_MainTex, uv);

                #if ETC1_EXTERNAL_ALPHA
                color.a = tex2D(_AlphaTex, uv).r;
                #endif

                return color;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 c = SampleSpriteTexture(IN.texcoord) * IN.color;

                if (_Outline > 0 && c.a != 0)
                {
                    float totalAlpha = 1.0;

                    // 最大支持 8 像素的描边粗细
                    [unroll]
                    for (int i = 1; i <= 8; i++)
                    {
                        if (i <= _OutlineSize + 0.5) // 用 outlineSize 控制实际范围
                        {
                            fixed4 pixelUp    = tex2D(_MainTex, IN.texcoord + fixed2(0,  i * _MainTex_TexelSize.y));
                            fixed4 pixelDown  = tex2D(_MainTex, IN.texcoord - fixed2(0,  i * _MainTex_TexelSize.y));
                            fixed4 pixelRight = tex2D(_MainTex, IN.texcoord + fixed2( i * _MainTex_TexelSize.x, 0));
                            fixed4 pixelLeft  = tex2D(_MainTex, IN.texcoord - fixed2( i * _MainTex_TexelSize.x, 0));

                            totalAlpha *= pixelUp.a * pixelDown.a * pixelRight.a * pixelLeft.a;
                        }
                    }

                    if (totalAlpha == 0)
                    {
                        c = _OutlineColor;
                    }
                }

                // 预乘一点 RGB，跟 Unity 默认 Sprite 一样
                c.rgb *= c.a;

                return c;
            }
            ENDCG
        }
    }
}
