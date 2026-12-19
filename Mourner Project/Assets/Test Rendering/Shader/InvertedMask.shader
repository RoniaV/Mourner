// Tests an occlusion mask by drawing pixels farther away than the stored depth.
Shader "Custom/InvertedMask"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex("Base (RGB) Gloss (A)", 2D) = "White" {}
    }
    
    Category
    {
        SubShader
        {
            Tags{"Queue" = "Transparent+1"}

            Pass
            {
                // Run after the standard transparent queue, test against existing depth and write depth for passing fragments.
                ZWrite On
                ZTest Greater
                Lighting On
                SetTexture [_MainTex] {}
            }
        }
    }

    FallBack "Specular",1
}
