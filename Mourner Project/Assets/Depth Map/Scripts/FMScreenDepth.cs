using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Requests the Built-in Render Pipeline depth-normals texture and passes it to a fullscreen material.
/// </summary>
[ExecuteAlways]
[RequireComponent (typeof(Camera))]
public class FMScreenDepth : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] Material mat;

    void Awake()
    {
        if (cam == null)
            cam = GetComponent<Camera>();

        cam.depthTextureMode = DepthTextureMode.DepthNormals;

        if(mat == null)
        {
            // If the scene does not supply a material, try to resolve a shader by name.
            mat = new Material(Shader.Find("FMScreenDepthNormal"));
        }
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        //Render source to screen
        //Graphics.Blit (source, destination);

        //Render source to screen with shader
        if (mat != null)
            Graphics.Blit(source, destination, mat);
    }
}
