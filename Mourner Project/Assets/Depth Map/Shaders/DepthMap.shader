// Image effect that shows the scene as a depth map: white close to the camera and black far away.
// DepthPreviewEffect applies it and sets the DepthNormals mode on the camera.
// For the Built-in Render Pipeline.
Shader "Mourner/DepthMap"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _WhiteDistance ("Fully white up to (meters)", Float) = 3
        _BlackDistance ("Fully black from (meters)", Float) = 15
        _SceneShading ("Scene light kept (0 = pure depth map)", Range(0, 1)) = 0.3
    }

    SubShader
    {
        // Full screen effect: no culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _CameraDepthNormalsTexture;
            float _WhiteDistance;
            float _BlackDistance;
            float _SceneShading;

            fixed4 frag(v2f_img i) : SV_Target
            {
                float depth;
                float3 normal;
                DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture, i.uv), depth, normal);

                // The decoded depth is linear from 0 to 1. Multiplied by the far plane it is a distance in meters
                float meters = depth * _ProjectionParams.z;
                float closeness = saturate((_BlackDistance - meters) / max(_BlackDistance - _WhiteDistance, 0.001));

                // Part of the scene light is kept so shapes and the bell light are still visible
                float light = saturate(Luminance(tex2D(_MainTex, i.uv).rgb));
                float value = closeness * lerp(1, light, _SceneShading);

                return fixed4(value, value, value, 1);
            }
            ENDCG
        }
    }
}
