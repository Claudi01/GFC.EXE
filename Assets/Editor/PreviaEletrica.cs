using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class PreviaEletrica
{
    private static readonly int PreviaShader = Shader.PropertyToID("_GfcPreviaEletrica");

    static PreviaEletrica()
    {
        Shader.SetGlobalFloat(PreviaShader, 0f);
        Camera.onPreRender += PrepararCamera;
        Camera.onPostRender += EncerrarCamera;
    }

    private static void PrepararCamera(Camera camera)
    {
        Shader.SetGlobalFloat(PreviaShader, camera.cameraType == CameraType.SceneView ? 1f : 0f);
    }

    private static void EncerrarCamera(Camera camera)
    {
        if (camera.cameraType == CameraType.SceneView)
            Shader.SetGlobalFloat(PreviaShader, 0f);
    }
}
