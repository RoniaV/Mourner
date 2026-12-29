// Surface shader that only shows the part of an object inside a circle around a world position.
// The center and the radius are set globally by RadiusClipController, so every material that uses this shader is clipped by the same circle.
// For the Built-in Render Pipeline.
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
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        half _Glossiness;
        half _Metallic;

        // Global values, set by RadiusClipController
        float4 _RadiusClipCenter;
        float _RadiusClipRadius;
        float _RadiusClipEnabled;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            // Nothing is drawn while there is no enabled RadiusClipController (the global value is 0 by default)
            if (_RadiusClipEnabled < 1)
                discard;

            // Discards the pixels outside the circle. The distance is measured on the XZ plane (the ground)
            float2 offset = _RadiusClipCenter.xz - IN.worldPos.xz;
            clip(_RadiusClipRadius * _RadiusClipRadius - dot(offset, offset));

            fixed4 color = tex2D(_MainTex, IN.uv_MainTex);
            o.Albedo = color.rgb;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = color.a;
        }
        ENDCG
    }

    FallBack "Diffuse"
}
