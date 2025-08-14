using UnityEngine;
using System.Collections;

public class ElectricAuraSpawner : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject electricPrefab;
    public Transform target;
    public Camera mainCamera;

    [Header("Materiales con Offset")]
    public Material[] offsetMaterials = new Material[4];

    [Header("Configuración del Aura")]
    public int cantidadRayos = 10;
    public float tiempoVida = 1.5f;
    public float distanciaDelPersonaje = 2f;

    [Header("Intervalo de Aparición")]
    public float tiempoEntreRayos = 0.3f;
    public float variacionTiempo = 0.1f;

    [Header("Variación de Posición")]
    public float variacionPosicion = 1.5f;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnElectricRay();

            float intervalo = tiempoEntreRayos + Random.Range(-variacionTiempo, variacionTiempo);
            intervalo = Mathf.Max(0.05f, intervalo); // Evita intervalos negativos o demasiado cortos
            yield return new WaitForSeconds(intervalo);
        }
    }

    void SpawnElectricRay()
    {
        if (electricPrefab == null || target == null || mainCamera == null || offsetMaterials.Length < 4)
            return;

        // Posición alrededor del personaje, dentro de un cubo
        float x = Random.Range(-variacionPosicion, variacionPosicion);
        float y = Random.Range(-variacionPosicion, variacionPosicion);
        float z = Random.Range(-variacionPosicion, variacionPosicion);

        Vector3 spawnPosition = target.position + new Vector3(x, y, z).normalized * distanciaDelPersonaje;

        // Instancia del prefab
        GameObject rayo = Instantiate(electricPrefab, spawnPosition, Quaternion.identity);

        // Asigna rotación mirando hacia la cámara
        Vector3 direccionCamara = mainCamera.transform.position - rayo.transform.position;
        if (direccionCamara != Vector3.zero)
            rayo.transform.rotation = Quaternion.LookRotation(direccionCamara);

        // Asigna un material aleatorio con offset
        Material mat = offsetMaterials[Random.Range(0, offsetMaterials.Length)];
        Renderer renderer = rayo.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material nuevoMat = new Material(mat); // Copia para no modificar el original
            renderer.material = nuevoMat;
        }

        // Destruye después del tiempo de vida
        Destroy(rayo, tiempoVida);
    }
}
