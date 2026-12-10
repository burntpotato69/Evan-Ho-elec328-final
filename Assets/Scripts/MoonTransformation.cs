using UnityEngine;

public class MoonTransformation : MonoBehaviour
{
    public Material moonMaterial;
    public Material discoMaterial;

    private Renderer moonRenderer;

    void Awake()
    {
        moonRenderer = GetComponent<Renderer>();
    }

    public void TransformToDisco()
    {
        moonRenderer.material = discoMaterial;
    }

    public void ResetMoon()
    {
        moonRenderer.material = moonMaterial;
    }
}