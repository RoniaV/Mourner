// Image effect of the bell vision: normal view inside the vision radius and a depth map beyond it
// (white close to the girl, black far away). DepthMapEffect applies it and VisionChanger sets the distances.
// The center and radius are the global RadiusClip values, so the color area matches the clipped geometry.
// For the Built-in Render Pipeline.
Shader "Mourner/DepthMap"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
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
            // The depth texture is drawn by each material, so it includes instanced terrain and clipped geometry
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            // Distances from the vision center, set by VisionChanger
            float _DepthWhiteDistance;
            float _DepthBlackDistance;
            float _SceneShading;

            float4x4 _ViewToWorld;
            float4 _Projection;

            float4 _RadiusClipCenter;
            float _RadiusClipRadius;
            float _VisionSaturation;
            float _VisionColorSoftness;

            // Extra vision areas (VisionBubble): xyz center, w radius
            float4 _RadiusClipAreas[32];
            float _RadiusClipAreaCount;
            float4 _VisionAreaLooks[32]; // x white distance, y black distance, z saturation

            // Colored lights seen over the depth map, sent by DepthMapLight
            float4 _DepthLightPositions[16]; // xyz position, w range
            float4 _DepthLightColors[16];    // rgb color, a surface strength
            float _DepthLightGlows[16];
            float _DepthLightCount;

            float3 AddDepthLights(float3 color, float3 worldPos)
            {
                float3 cameraPos = mul(_ViewToWorld, float4(0, 0, 0, 1)).xyz;
                float3 ray = worldPos - cameraPos;
                float rayLength = length(ray);
                ray /= rayLength;

                for (int n = 0; n < 16; n++)
                {
                    if (n >= _DepthLightCount)
                        break;

                    float3 lightPos = _DepthLightPositions[n].xyz;
                    float range = max(_DepthLightPositions[n].w, 0.001);

                    // Light reaching the surface
                    float surface = saturate(1 - distance(worldPos, lightPos) / range);
                    surface = saturate(surface * surface * _DepthLightColors[n].a);

                    // Glow in the air: closest point to the light on the ray from the camera to the surface
                    float3 closest = cameraPos + ray * clamp(dot(lightPos - cameraPos, ray), 0, rayLength);
                    float glow = saturate(1 - distance(closest, lightPos) / range);
                    glow = saturate(glow * glow * _DepthLightGlows[n]);

                    color = lerp(color, _DepthLightColors[n].rgb, max(surface, glow));
                }

                return color;
            }

            // 1 up to the white distance from a vision center, 0 from the black distance
            float Closeness(float3 worldPos, float3 center, float white, float black)
            {
                return saturate((black - distance(worldPos, center)) / max(black - white, 0.001));
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float rawDepth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv);
                float depth = LinearEyeDepth(rawDepth);
                fixed3 scene = tex2D(_MainTex, i.uv).rgb;
                float light = saturate(Luminance(scene));

                // World position of the pixel
                float2 ndc = i.uv * 2 - 1;
                float3 viewPos = float3((ndc + _Projection.zw) / _Projection.xy * depth, -depth);
                float3 worldPos = mul(_ViewToWorld, float4(viewPos, 1)).xyz;

                // The girl and every bubble have their own depth map and color area, all with the same look.
                // The distances are measured from the area centers and not from the camera, so nothing changes when it moves
                float closeness = Closeness(worldPos, _RadiusClipCenter.xyz, _DepthWhiteDistance, _DepthBlackDistance);

                // Like the clipped geometry, the color fades inwards and ends at the radius.
                // The soft edge is never wider than the radius, so the center keeps its full color
                float dist = length(worldPos.xz - _RadiusClipCenter.xz);
                float girlSoftness = max(min(_VisionColorSoftness, _RadiusClipRadius), 0.001);
                float inside = 1 - smoothstep(_RadiusClipRadius - girlSoftness, _RadiusClipRadius, dist);
                float color = inside * _VisionSaturation;

                for (int n = 0; n < 32; n++)
                {
                    if (n >= _RadiusClipAreaCount)
                        break;

                    float3 center = _RadiusClipAreas[n].xyz;
                    float radius = _RadiusClipAreas[n].w;
                    float3 look = _VisionAreaLooks[n].xyz;

                    closeness = max(closeness, Closeness(worldPos, center, look.x, look.y));

                    float softness = max(min(_VisionColorSoftness, radius), 0.001);
                    float inBubble = 1 - smoothstep(radius - softness, radius, length(worldPos.xz - center.xz));

                    inside = max(inside, inBubble);
                    color = max(color, inBubble * look.z);
                }

                // Nothing is drawn on the sky
                float onGeometry = step(Linear01Depth(rawDepth), 0.999);
                float depthMap = closeness * onGeometry * lerp(1, light, _SceneShading);
                float3 beyond = AddDepthLights(depthMap.xxx, worldPos);

                float saturation = color / max(inside, 0.001);
                inside *= onGeometry;

                float3 visible = lerp(light.xxx, scene, saturation);

                return fixed4(lerp(beyond, visible, inside), 1);
            }
            ENDCG
        }
    }
}
