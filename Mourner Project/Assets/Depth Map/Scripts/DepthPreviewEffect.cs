using UnityEngine;

/// <summary>Applies the DepthPreview shader to the camera image. It uses OnRenderImage, so it only works in the Built-in Render Pipeline.</summary>
[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class DepthPreviewEffect : MonoBehaviour
{
    [Tooltip("Material that uses the Custom/DepthPreview shader. Assign it so the shader is included in builds.")]
    [SerializeField] Material material;


    void OnEnable()
    {
        GetComponent<Camera>().depthTextureMode |= DepthTextureMode.DepthNormals;

        // Without a material assigned, the shader is searched by name (it only works in builds if the shader is included in them)
        if (material == null)
        {
            Shader shader = Shader.Find("Custom/DepthPreview");

            if (shader != null)
                material = new Material(shader);
        }
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (material != null)
            Graphics.Blit(source, destination, material);
        else
            Graphics.Blit(source, destination);
    }
}
