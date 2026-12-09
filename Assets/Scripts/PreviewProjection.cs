using UnityEngine;

public class PreviewProjection : MonoBehaviour
{
    [SerializeField] private Camera projectorCamera;
    [SerializeField] private Renderer previewRock;

    private MaterialPropertyBlock properties;

    private void Awake()
    {
        properties = new MaterialPropertyBlock();
    }

    private void LateUpdate()
    {
        if (!projectorCamera || !previewRock ||
            !projectorCamera.targetTexture)
            return;

        Matrix4x4 vp =
            projectorCamera.projectionMatrix *
            projectorCamera.worldToCameraMatrix;

        previewRock.GetPropertyBlock(properties);

        properties.SetTexture(
            "_UserViewTexture",
            projectorCamera.targetTexture
        );

        properties.SetMatrix(
            "_UserViewProjection",
            vp
        );

        previewRock.SetPropertyBlock(properties);
    }
}