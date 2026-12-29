// Surface shader that only shows the parts of an object inside the vision areas: solid inside and
// dissolving in a fine dither pattern towards the edge.
// The main circle is set globally by RadiusClipController, and more circles can be added with the _RadiusClipArea globals.
// The distance is measured on the XZ plane (the ground). For the Built-in Render Pipeline.
Shader "Custom/RadiusClip"
{
    Properties
    {
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Glossiness ("Smoothness", Range(0, 1)) = 0.5
        _Metallic ("Metallic", Range(0, 1)) = 0.0
    }

    SubShader
    {
        // Opaque, so the visible pixels are written to the depth texture like any other geometry
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGINCLUDE
        #include "UnityCG.cginc"

        // Global values, set by RadiusClipController
        float4 _RadiusClipCenter;
        float _RadiusClipRadius;
        float _RadiusClipEnabled;
        float _RadiusClipSoftness;

        // Extra circles: xyz center, w radius
        float4 _RadiusClipAreas[32];
        float _RadiusClipAreaCount;

        // 1 inside a circle, fading to 0 at its radius
        float CircleVisibility(float3 worldPos, float3 center, float radius)
        {
            float dist = length(center.xz - worldPos.xz);
            return 1 - smoothstep(radius - max(_RadiusClipSoftness, 0.001), radius, dist);
        }

        // Discards the pixel depending on its visibility. The pattern changes pixel by pixel on screen,
        // so the edge looks progressively more transparent while every drawn pixel stays solid
        void ClipByRadius(float3 worldPos, float4 screenPos)
        {
            // Nothing is drawn while there is no enabled RadiusClipController (the global value is 0 by default)
            clip(_RadiusClipEnabled - 0.5);

            float visibility = CircleVisibility(worldPos, _RadiusClipCenter.xyz, _RadiusClipRadius);

            for (int n = 0; n < 32; n++)
            {
                if (n >= _RadiusClipAreaCount)
                    break;

                visibility = max(visibility, CircleVisibility(worldPos, _RadiusClipAreas[n].xyz, _RadiusClipAreas[n].w));
            }

            // Interleaved gradient noise
            float2 pixel = floor(screenPos.xy / screenPos.w * _ScreenParams.xy);
            float noise = frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715))));

            clip(visibility - noise * 0.999 - 0.0005);
        }
        ENDCG

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        sampler2D _MainTex;
        half _Glossiness;
        half _Metallic;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float4 screenPos;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            ClipByRadius(IN.worldPos, IN.screenPos);

            o.Albedo = tex2D(_MainTex, IN.uv_MainTex).rgb;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
        }
        ENDCG

        // Used for shadows and for the camera depth texture, with the same pattern as the color pass
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_shadowcaster

            struct v2f
            {
                V2F_SHADOW_CASTER;
                float3 worldPos : TEXCOORD1;
                float4 screenPos : TEXCOORD2;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.screenPos = ComputeScreenPos(UnityObjectToClipPos(v.vertex));
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                ClipByRadius(i.worldPos, i.screenPos);
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }
}
