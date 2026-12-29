using UnityEngine;

/// <summary>Camera effect for the DepthMap shader: asks for the depth texture and passes what is needed to get world positions.</summary>
[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class DepthMapEffect : MonoBehaviour
{
    [SerializeField] Material material;

    private Camera effectCamera;


    void OnEnable()
    {
        effectCamera = GetComponent<Camera>();
        effectCamera.depthTextureMode |= DepthTextureMode.Depth;
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (material == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        Matrix4x4 projection = effectCamera.projectionMatrix;

        material.SetMatrix("_ViewToWorld", effectCamera.cameraToWorldMatrix);
        material.SetVector("_Projection", new Vector4(projection.m00, projection.m11, projection.m02, projection.m12));
        Graphics.Blit(source, destination, material);
    }
}
