Shader "Unlit/URP_StylizedOutline"
{
    Properties
    {

        _OutlineColor("Outline Color", Color) = (0,0,0,1)
        _OutlineThickness("Outline Thickness", Range(0,0.2)) = 0.04

    }

    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "Queue"="Geometry"
            "RenderPipeline"="UniversalRenderPipeline"
        }

        // ============================
        // Pass 1 : Outline
        // ============================
        Pass
        {
            Name "Outline"
            Tags { "LightMode"="UniversalForward" }

            Cull Front      // 只画背面，形成外边缘
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _OutlineColor;
                float  _OutlineThickness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
            };

            Varyings vert (Attributes IN)
            {
                Varyings OUT;

                // 转到世界空间
                float3 posWS    = TransformObjectToWorld(IN.positionOS.xyz);
                float3 normalWS = normalize(TransformObjectToWorldNormal(IN.normalOS));

                // 沿法线放大模型，形成“外壳”
                posWS += normalWS * _OutlineThickness;

                OUT.positionHCS = TransformWorldToHClip(posWS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            float4 frag (Varyings IN) : SV_Target
            {
                // 直接输出纯描边颜色
                return _OutlineColor;
            }

            ENDHLSL
        }

        // ============================
        // Pass 2 : Main (Unlit)
        // ============================

}
}