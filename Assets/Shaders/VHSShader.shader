Shader "Custom/VHSShaderFull"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _TimeOffset ("Time", Float) = 0
        _NoiseIntensity ("Noise Intensity", Float) = 0.2
        _ScanlineIntensity ("Scanline Intensity", Float) = 0.1
        _GlitchStrength ("Glitch Strength", Float) = 0.005
        _RGBSplitStrength ("RGB Split Strength", Float) = 0.003
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _TimeOffset;
            float _NoiseIntensity;
            float _ScanlineIntensity;
            float _GlitchStrength;
            float _RGBSplitStrength;

            float rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898, 78.233))) * 43758.5453);
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;

                // ⏳ Slow sine distortion
                uv.y += sin((uv.x + _TimeOffset * 0.5) * 15.0) * 0.002;

                // 🎞️ Tape glitch horizontal strip
                float glitchLine = floor(uv.y * 60.0);
                float glitchChance = rand(float2(glitchLine, _TimeOffset * 0.5));
                if (glitchChance > 0.97)
                {
                    uv.x += rand(float2(_TimeOffset, glitchLine)) * _GlitchStrength;
                }

                // 📺 RGB offset (slight channel shifting)
                float2 offset = float2(_RGBSplitStrength, 0.0);
                float r = tex2D(_MainTex, uv + offset).r;
                float g = tex2D(_MainTex, uv).g;
                float b = tex2D(_MainTex, uv - offset).b;

                float scanline = sin(uv.y * 600.0) * _ScanlineIntensity;
                float noise = (rand(uv + _TimeOffset * 0.5) - 0.5) * _NoiseIntensity;

                float3 color = float3(r, g, b);
                color += scanline + noise;

                return float4(color, 1.0);
            }
            ENDCG
        }
    }
}
