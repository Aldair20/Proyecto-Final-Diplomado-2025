using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using System.Collections;

public class CableCambioNivel : MonoBehaviour
{
    [Header("Referencias del Jugador")]
    public GameObject player;
    public GameObject playerVisual;
    public GameObject armaVisual;
    public GameObject formaElectricaPrefab;
    public GameObject particulasRayoPrefab;
    public Animator playerAnimator;

    [Header("Puntos de destino")]
    public Transform primerDestino;
    public Transform segundoDestino; // Solo para dirección

    [Header("Configuraciones")]
    public float velocidad = 10f;
    public string botonInteractivo = "Interactive";

    [Header("Transición de escena")]
    public Image imagenFade;
    public float duracionFade = 2f;
    public int numeroEscenaCambio = 2;

    [Header("Datos de guardado")]
    public Vector3 nuevaPosicion;
    public Vector3 nuevaRotacion;

    [Header("Audio")]
    public AudioSource audioElectricidad;
    public AudioSource audioSoundtrack;

    [Header("Control de pausa")]
    public MonoBehaviour scriptPausa;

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
            StartCoroutine(TransicionarJugadorCambioNivel());
        }
    }

    private IEnumerator TransicionarJugadorCambioNivel()
    {
        enTransicion = true;

        GuardarNuevoArchivo();

        if (scriptPausa != null)
            scriptPausa.enabled = false;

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
        {
            particulas = Instantiate(particulasRayoPrefab, player.transform.position, Quaternion.identity);
            particulas.transform.localScale = Vector3.one;
        }

        if (audioElectricidad != null)
            audioElectricidad.Play();

        // Mover hasta el primer destino
        while (Vector3.Distance(player.transform.position, primerDestino.position) > 0.1f)
        {
            Vector3 direccion = (primerDestino.position - player.transform.position).normalized;
            Vector3 movimiento = direccion * velocidad * Time.deltaTime;

            player.transform.position += movimiento;

            forma.transform.position = player.transform.position;
            
            if (direccion != Vector3.zero)
                forma.transform.rotation = Quaternion.LookRotation(direccion);

            if (particulas != null)
            {
                particulas.transform.position = player.transform.position;
                particulas.transform.localScale = Vector3.one;
            }

            yield return null;
        }

        player.transform.position = primerDestino.position;

        Vector3 direccionFinal = (segundoDestino.position - player.transform.position).normalized;

        if (imagenFade != null)
        {
            imagenFade.gameObject.SetActive(true);

            float tiempo = 0f;
            float volElectricidadInicial = audioElectricidad != null ? audioElectricidad.volume : 0f;
            float volSoundtrackInicial = audioSoundtrack != null ? audioSoundtrack.volume : 0f;

            while (tiempo < duracionFade)
            {
                float t = tiempo / duracionFade;

                // Fade visual
                Color c = imagenFade.color;
                c.a = Mathf.Lerp(0f, 1f, t);
                imagenFade.color = c;

                // Fade de audio
                if (audioElectricidad != null)
                    audioElectricidad.volume = Mathf.Lerp(volElectricidadInicial, 0f, t);
                if (audioSoundtrack != null)
                    audioSoundtrack.volume = Mathf.Lerp(volSoundtrackInicial, 0f, t);

                // Movimiento final
                player.transform.position += direccionFinal * velocidad * Time.deltaTime;

                forma.transform.position = player.transform.position;
                if (direccionFinal != Vector3.zero)
                    forma.transform.rotation = Quaternion.LookRotation(direccionFinal);

                if (particulas != null)
                {
                    particulas.transform.position = player.transform.position;
                    particulas.transform.localScale = Vector3.one;
                }

                tiempo += Time.deltaTime;
                yield return null;
            }

            Color cf = imagenFade.color;
            cf.a = 1f;
            imagenFade.color = cf;
        }

        SceneManager.LoadScene(numeroEscenaCambio);
    }

    void GuardarNuevoArchivo()
    {
        string ruta = Path.Combine(Application.persistentDataPath, "save.txt");

        try
        {
            string contenido = $"Scene{numeroEscenaCambio}\n" +
                               $"{nuevaPosicion.x.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaPosicion.y.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaPosicion.z.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaRotacion.x.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaRotacion.y.ToString(System.Globalization.CultureInfo.InvariantCulture)}\n" +
                               $"{nuevaRotacion.z.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

            File.WriteAllText(ruta, contenido);
            Debug.Log("Archivo de guardado actualizado para cambio de nivel en: " + ruta);
        }
        catch (IOException e)
        {
            Debug.LogError("Error al guardar el archivo: " + e.Message);
        }
    }
}
