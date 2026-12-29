// Image effect that shows the depth of the scene as a grayscale image (black is close to the camera, white is far).
// It reads the camera depth and normals texture, so the camera needs DepthTextureMode.DepthNormals (DepthPreviewEffect sets it).
// For the Built-in Render Pipeline. Meant for debugging.
Shader "Custom/DepthPreview"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {
        // Full screen effect: no culling or depth
        Cull Off ZWrite Off ZTest Always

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
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            sampler2D _CameraDepthNormalsTexture;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, i.uv);

                // The depth and the normals are stored together in one texture. DecodeDepthNormal separates them
                float depth;
                float3 normal;
                DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture, i.uv), depth, normal);

                // Linear depth: 0 at the camera and 1 at the far clip plane
                color.rgb = depth;

                return color;
            }
            ENDCG
        }
    }
}
