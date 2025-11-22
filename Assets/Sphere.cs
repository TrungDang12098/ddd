using UnityEngine;

public class ChangeSphereColor : MonoBehaviour
{
    public Renderer sphereRenderer; // Kéo Sphere vào đây từ Inspector

    public void ChangeToGreen()
    {
        if (sphereRenderer != null)
        {
            sphereRenderer.material.color = Color.green;
        }
    }
}
