using UnityEngine;

public class MaterialOffsetScroller : MonoBehaviour
{
    [Tooltip("Material que se moverá")]
    public Material material;

    [Tooltip("Velocidad de desplazamiento en el eje X")]
    public float scrollSpeedX = 0.01f;

    [Tooltip("Velocidad de desplazamiento en el eje Y")]
    public float scrollSpeedY = 0.01f;

    private Vector2 currentOffset = Vector2.zero;

    void Update()
    {
        if (material != null)
        {
            // Calculamos nuevo offset
            currentOffset.x += scrollSpeedX * Time.deltaTime;
            currentOffset.y += scrollSpeedY * Time.deltaTime;

            // Asignamos el nuevo offset
            material.mainTextureOffset = currentOffset;
        }
    }
}
