Shader "ElementChaser/UI/Invisibility Mist"
{
    Properties
    {
        [PerRendererData] _MainTex ("UI Texture", 2D) = "white" {}

        _MistTex ("Mist Texture", 2D) = "black" {}
        _NoiseTex ("Noise Texture", 2D) = "gray" {}
        _Color ("Mist Color", Color) = (0.7, 0.94, 1, 1)

        _Opacity ("Opacity", Range(0, 1)) = 0.7
        _Strength ("Effect Strength", Range(0, 1)) = 1
        _Density ("Mist Density", Range(0.1, 8)) = 4

        _MistScale ("Mist Scale", Range(0.2, 4)) = 1
        _NoiseScale ("Noise Scale", Range(0.5, 8)) = 2.5
        _FlowSpeed ("Flow Speed", Range(0, 0.2)) = 0.025
        _Distortion ("Distortion", Range(0, 0.2)) = 0.06

        _EdgeWidth ("Edge Width", Range(0.02, 0.4)) = 0.18
        _EdgeSoftness ("Edge Softness", Range(0.1, 1)) = 0.9
        _EdgeNoise ("Edge Noise", Range(0, 0.08)) = 0.025

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15

        [HideInInspector]
        [Toggle(UNITY_UI_ALPHACLIP)]
        _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM

            #pragma vertex TransformVertex
            #pragma fragment ShadeFragment
            #pragma target 3.0

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"

            struct VertexInput
            {
                float4 Position : POSITION;
                float4 Color : COLOR;
                float2 UV : TEXCOORD0;

                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct VertexOutput
            {
                float4 Position : SV_POSITION;
                float4 Color : COLOR;
                float2 UV : TEXCOORD0;
                float2 LocalPosition : TEXCOORD1;

                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MistTex;
            sampler2D _NoiseTex;

            float4 _Color;
            float4 _ClipRect;

            float _Opacity;
            float _Strength;
            float _Density;
            float _MistScale;
            float _NoiseScale;
            float _FlowSpeed;
            float _Distortion;
            float _EdgeWidth;
            float _EdgeSoftness;
            float _EdgeNoise;

            VertexOutput TransformVertex(VertexInput input)
            {
                VertexOutput output;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.Position = UnityObjectToClipPos(input.Position);
                output.LocalPosition = input.Position.xy;
                output.UV = input.UV;
                output.Color = input.Color * _Color;

                return output;
            }

            fixed4 ShadeFragment(VertexOutput input) : SV_Target
            {
                // 화면비에 맞춘 안개 무늬
                float shortSide = max(
                    1.0,
                    min(_ScreenParams.x, _ScreenParams.y));

                float2 aspect = _ScreenParams.xy / shortSide;
                float2 uv = (input.UV - 0.5) * aspect + 0.5;
                float time = _Time.y;

                // 서로 다른 방향으로 흐르는 노이즈
                float noiseA = tex2D(
                    _NoiseTex,
                    uv * _NoiseScale
                    + time * float2(0.013, -0.009)).r;

                float noiseB = tex2D(
                    _NoiseTex,
                    uv * _NoiseScale * 1.37
                    + float2(0.31, 0.73)
                    + time * float2(-0.008, 0.011)).r;

                float2 distortion =
                    (float2(noiseA, noiseB) - 0.5)
                    * _Distortion;

                // 안개 두 겹의 흐름과 일렁임
                float2 mistUV = uv * _MistScale;
                float2 flow = time * _FlowSpeed * float2(1.0, 0.35);

                float mistA = tex2D(
                    _MistTex,
                    mistUV + flow + distortion).r;

                float mistB = tex2D(
                    _MistTex,
                    mistUV * 1.23
                    - flow * 0.65
                    - distortion
                    + float2(0.43, 0.17)).r;

                float density = saturate(
                    max(mistA, mistB * 0.7) * _Density);

                // 화면에 고정된 가장자리 마스크
                float2 edgeDistance =
                    min(input.UV, 1.0 - input.UV) * aspect;

                float distanceToEdge = min(
                    edgeDistance.x,
                    edgeDistance.y);

                float edgeWidth = max(
                    0.001,
                    _EdgeWidth
                    + (noiseA + noiseB - 1.0) * _EdgeNoise);

                float edgeMask = 1.0 - smoothstep(
                    edgeWidth * (1.0 - _EdgeSoftness),
                    edgeWidth,
                    distanceToEdge);

                float alpha = saturate(
                    density
                    * edgeMask
                    * _Opacity
                    * _Strength
                    * input.Color.a);

                #ifdef UNITY_UI_CLIP_RECT
                float2 isInside =
                    step(_ClipRect.xy, input.LocalPosition)
                    * step(input.LocalPosition, _ClipRect.zw);

                alpha *= isInside.x * isInside.y;
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(alpha - 0.001);
                #endif

                return fixed4(input.Color.rgb, alpha);
            }

            ENDCG
        }
    }

    FallBack Off
}