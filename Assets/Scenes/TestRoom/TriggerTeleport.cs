using UnityEngine;
using System.IO;

public class TriggerTeleport : MonoBehaviour
{
    [Header("Referencias del Jugador")]
    public GameObject player;
    public GameObject playerVisual;
    public GameObject armaVisual;
    public GameObject formaElectricaPrefab;
    public GameObject particulasRayoPrefab;
    public Animator playerAnimator;

    [Header("Puntos de destino")]
    public Transform[] puntosDestino;

    [Header("Configuraciones")]
    public float velocidad = 10f;
    public string botonInteractivo = "Interactive";

    [Tooltip("Distancia mínima para considerar que el jugador llegó al destino")]
    public float margenLlegada = 0.3f; 

    [Header("Datos de guardado")]
    public int numeroEscena = 1;
    public Vector3 nuevaPosicion; // X Y Z
    public Vector3 nuevaRotacion; // X Y Z

    [Header("Audio")]
    public AudioSource audioElectricidad; // ← referencia al sonido de electricidad

    private bool jugadorDentro = false;
    private bool enTransicion = false;

    private SkinnedMeshRenderer skinnedMeshRenderer;
    private MeshRenderer armaMeshRenderer;
    private Rigidbody rb;
    private MonoBehaviour[] scriptsMovimiento;

    private void Start()
    {
        if (playerVisual != null)
            skinnedMeshRenderer = playerVisual.GetComponentInChildren<SkinnedMeshRenderer>();

        if (armaVisual != null)
            armaMeshRenderer = armaVisual.GetComponentInChildren<MeshRenderer>();

        if (playerAnimator != null)
            playerAnimator.SetBool("Fall", true);

        rb = player.GetComponent<Rigidbody>();
        scriptsMovimiento = player.GetComponents<MonoBehaviour>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
            jugadorDentro = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player)
            jugadorDentro = false;
    }

    private void Update()
    {
        if (jugadorDentro && !enTransicion && Input.GetButtonDown(botonInteractivo))
        {
            StartCoroutine(TransicionarJugador());
        }
    }

    private System.Collections.IEnumerator TransicionarJugador()
    {
        enTransicion = true;

        // Guardar nuevo punto
        GuardarNuevoArchivo();

        // Activar animación "Fall"
        if (playerAnimator != null)
            playerAnimator.SetBool("Fall", true);

        if (skinnedMeshRenderer != null)
            skinnedMeshRenderer.enabled = false;

        if (armaMeshRenderer != null)
            armaMeshRenderer.enabled = false;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        foreach (var script in scriptsMovimiento)
        {
            if (script != this)
                script.enabled = false;
        }

        GameObject forma = Instantiate(formaElectricaPrefab, player.transform.position, player.transform.rotation);
        GameObject particulas = null;

        if (particulasRayoPrefab != null)
            particulas = Instantiate(particulasRayoPrefab, player.transform.position, Quaternion.identity);

        // 🔊 Reproducir sonido de electricidad al iniciar
        if (audioElectricidad != null)
            audioElectricidad.Play();

        // Movimiento a través de los puntos
        for (int i = 0; i < puntosDestino.Length; i++)
        {
            Transform destino = puntosDestino[i];

            while (Vector3.Distance(player.transform.position, destino.position) > margenLlegada)
            {
                Vector3 direccion = (destino.position - player.transform.position).normalized;
                Vector3 movimiento = direccion * velocidad * Time.deltaTime;

                player.transform.position += movimiento;
                forma.transform.position = player.transform.position;

                if (direccion != Vector3.zero)
                    forma.transform.rotation = Quaternion.LookRotation(direccion);

                if (particulas != null)
                    particulas.transform.position = player.transform.position;

                yield return null;
            }

            // Aseguramos que quede exactamente en el destino al terminar
            player.transform.position = destino.position;
            forma.transform.position = destino.position;

            if (particulas != null)
                particulas.transform.position = destino.position;
        }

        // 🔇 Pausar sonido cuando vuelve al jugador
        if (audioElectricidad != null)
            audioElectricidad.Pause();

        if (rb != null)
            rb.isKinematic = false;

        foreach (var script in scriptsMovimiento)
        {
            if (script != this)
                script.enabled = true;
        }

        if (skinnedMeshRenderer != null)
            skinnedMeshRenderer.enabled = true;

        if (armaMeshRenderer != null)
            armaMeshRenderer.enabled = true;

        Destroy(forma);
        if (particulas != null)
            Destroy(particulas);

        if (playerAnimator != null)
            playerAnimator.SetBool("Fall", true);

        enTransicion = false;
    }

    void GuardarNuevoArchivo()
    {
        string ruta = Path.Combine(Application.persistentDataPath, "save.txt");

        try
        {
            string contenido = $"Scene{numeroEscena}\n" +
                               $"{nuevaPosicion.x.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaPosicion.y.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaPosicion.z.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaRotacion.x.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaRotacion.y.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaRotacion.z.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

            File.WriteAllText(ruta, contenido);
            Debug.Log("Archivo de guardado actualizado en: " + ruta);
        }
        catch (IOException e)
        {
            Debug.LogError("Error al guardar el archivo: " + e.Message);
        }
    }
}
