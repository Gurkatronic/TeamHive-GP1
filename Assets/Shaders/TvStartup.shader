Shader "UI/TVStartup"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Overlay Color", Color) = (0, 0, 0, 1)
        _Progress ("Progress", Range(0, 1)) = 0
        _DotRadius ("Center Dot Radius", Range(0.005, 0.05)) = 0.018
        _LineThickness ("Horizontal Line Thickness", Range(0.001, 0.03)) = 0.006
        _WaveAmplitude ("Line Wave Amount", Range(0, 0.03)) = 0.008
        _WaveFrequency ("Line Wave Frequency", Float) = 14.0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _Progress;
            float _DotRadius;
            float _LineThickness;
            float _WaveAmplitude;
            float _WaveFrequency;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Center UVs around (0,0) from -0.5 to 0.5
                float2 centered = i.uv - 0.5;

                // Subtle CRT wave along the horizontal beam (fades out as screen opens)
                float openAmount = smoothstep(0.55, 1.0, _Progress);
                float wave = (sin(centered.x * _WaveFrequency) * 0.65 + sin(centered.x * _WaveFrequency * 2.3 + 1.2) * 0.35);
                centered.y += wave * _WaveAmplitude * (1.0 - openAmount);

                // Phase 1 (0.0 -> 0.15): Center dot pops in
                float dotScale = smoothstep(0.0, 0.15, _Progress);
                float aspect = _ScreenParams.x / _ScreenParams.y;
                float2 dotUV = float2(centered.x * aspect, centered.y);
                float dotMask = step(length(dotUV), _DotRadius * dotScale);

                // Phase 2 (0.12 -> 0.55): Horizontal line expands outward
                float halfWidth = smoothstep(0.12, 0.55, _Progress) * 0.52;

                // Phase 3 (0.55 -> 1.0): Vertical curtain opens to full screen
                float halfHeight = lerp(_LineThickness * dotScale, 0.55, openAmount);

                float boxX = step(abs(centered.x), halfWidth);
                float boxY = step(abs(centered.y), halfHeight);
                float beamMask = boxX * boxY;

                // Combine dot + beam and invert so the white shape becomes transparent (alpha = 0)
                float revealMask = saturate(max(dotMask, beamMask));
                fixed4 col = i.color;
                col.a *= (1.0 - revealMask);

                return col;
            }
            ENDCG
        }
    }
}