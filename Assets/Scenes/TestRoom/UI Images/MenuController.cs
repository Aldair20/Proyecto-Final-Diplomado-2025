using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Globalization;

public class MenuController : MonoBehaviour
{
    [Header("Opciones del menú principal")]
    public GameObject opcion1;
    public GameObject selector1;
    public GameObject opcion2;
    public GameObject selector2;
    public GameObject opcion3;
    public GameObject selector3;

    [Header("Submenú de partida")]
    public GameObject opcionJuegoVacio; // Imagen de fondo o layout del submenú
    public GameObject nuevaPartida;     // Se asume que tiene un hijo que es el selector
    public GameObject continuarPartida; // Se asume que tiene un hijo que es el selector

    [Header("Submenú de controles")]
    public GameObject controlTeclado;
    public GameObject controlController;

    [Header("Auxiliar para fade")]
    public Image fadeImage;
    public float fadeSpeed = 1f;

    [Header("Música")]
    public AudioSource musica;
    public float fadeMusicSpeed = 1f;

    [Header("Sonido")]
    public AudioSource cambioOpcionSound;
    public AudioSource confirmacionSound;

    private int currentIndex = 0;
    private int subMenuIndex = 0;
    private bool isTransitioning = false;

    // control de en qué submenú estamos
    private bool inSubMenuPartida = false;
    private bool inSubMenuControles = false;

    // Control de input
    private float inputCooldown = 0.3f;
    private float inputTimer = 0f;
    private bool hasStartedInput = false;

    private string rutaArchivo;

    // Variable que indica si hay partida para continuar
    private bool puedeContinuar = false;

    void Start()
    {
        rutaArchivo = Path.Combine(Application.persistentDataPath, "save.txt");
        UpdateMenuVisuals();

        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
        }

        // Desactivar todo al inicio
        opcionJuegoVacio.SetActive(false);
        nuevaPartida.SetActive(false);
        continuarPartida.SetActive(false);
        controlTeclado.SetActive(false);
        controlController.SetActive(false);
    }

    void Update()
    {
        if (isTransitioning) return;

        inputTimer -= Time.deltaTime;
        float vertical = Input.GetAxisRaw("Vertical");
        float horizontal = Input.GetAxisRaw("Horizontal");

        if (!hasStartedInput)
        {
            if (Mathf.Abs(vertical) < 0.1f && Mathf.Abs(horizontal) < 0.1f)
                hasStartedInput = true;
            return;
        }

        if (!inSubMenuPartida && !inSubMenuControles)
        {
            HandleMainMenuInput(vertical);
        }
        else if (inSubMenuPartida)
        {
            HandleSubMenuPartidaInput(vertical);
        }
        else if (inSubMenuControles)
        {
            HandleSubMenuControlesInput(horizontal);
        }
    }

    private void HandleMainMenuInput(float vertical)
    {
        if (inputTimer <= 0f)
        {
            if (vertical > 0.5f && currentIndex > 0)
            {
                currentIndex--;
                inputTimer = inputCooldown;
                UpdateMenuVisuals();
                PlayOptionChangeSound();
            }
            else if (vertical < -0.5f && currentIndex < 2)
            {
                currentIndex++;
                inputTimer = inputCooldown;
                UpdateMenuVisuals();
                PlayOptionChangeSound();
            }
        }

        if (Input.GetButtonDown("ATK"))
        {
            PlayConfirmationSound();
            switch (currentIndex)
            {
                case 0: // JUGAR
                    puedeContinuar = File.Exists(rutaArchivo) && SaveValido();
                    if (puedeContinuar)
                    {
                        EntrarSubMenuPartida();
                    }
                    else
                    {
                        CrearNuevoSave();
                        StartCoroutine(FadeOutAndChangeScene(2));
                    }
                    break;
                case 1: // OPCIONES -> en este caso, submenú de controles
                    EntrarSubMenuControles();
                    break;
                case 2: // SALIR
                    StartCoroutine(FadeOutAndExitGame());
                    break;
            }
        }
    }

    private void HandleSubMenuPartidaInput(float vertical)
    {
        if (inputTimer <= 0f)
        {
            if (vertical > 0.5f && subMenuIndex > 0)
            {
                subMenuIndex--;
                inputTimer = inputCooldown;
                UpdateSubMenuPartidaVisuals();
                PlayOptionChangeSound();
            }
            else if (vertical < -0.5f && subMenuIndex < 1 && puedeContinuar)
            {
                subMenuIndex++;
                inputTimer = inputCooldown;
                UpdateSubMenuPartidaVisuals();
                PlayOptionChangeSound();
            }
        }

        if (Input.GetButtonDown("ATK"))
        {
            PlayConfirmationSound();
            if (subMenuIndex == 0) // Nueva Partida
            {
                CrearNuevoSave();
                StartCoroutine(FadeOutAndChangeScene(2));
            }
            else if (subMenuIndex == 1) // Continuar Partida
            {
                ContinuarPartida();
            }
        }

        if (Input.GetButtonDown("Jump")) // Volver
        {
            PlayOptionChangeSound();
            SalirSubMenuPartida();
        }
    }

    private void HandleSubMenuControlesInput(float horizontal)
    {
        if (inputTimer <= 0f)
        {
            if (horizontal > 0.5f) // Derecha -> Controller
            {
                subMenuIndex = 1;
                inputTimer = inputCooldown;
                UpdateSubMenuControlesVisuals();
                PlayOptionChangeSound();
            }
            else if (horizontal < -0.5f) // Izquierda -> Teclado
            {
                subMenuIndex = 0;
                inputTimer = inputCooldown;
                UpdateSubMenuControlesVisuals();
                PlayOptionChangeSound();
            }
        }

        if (Input.GetButtonDown("ATK") || Input.GetButtonDown("Jump"))
        {
            PlayOptionChangeSound();
            SalirSubMenuControles();
        }
    }

    void UpdateMenuVisuals()
    {
        opcion1.SetActive(currentIndex == 0);
        selector1.SetActive(currentIndex == 0);

        opcion2.SetActive(currentIndex == 1);
        selector2.SetActive(currentIndex == 1);

        opcion3.SetActive(currentIndex == 2);
        selector3.SetActive(currentIndex == 2);
    }

    void UpdateSubMenuPartidaVisuals()
    {
        nuevaPartida.SetActive(subMenuIndex == 0);
        continuarPartida.SetActive(subMenuIndex == 1 && puedeContinuar);

        if (nuevaPartida.transform.childCount > 0)
            nuevaPartida.transform.GetChild(0).gameObject.SetActive(subMenuIndex == 0);

        if (continuarPartida.transform.childCount > 0)
            continuarPartida.transform.GetChild(0).gameObject.SetActive(subMenuIndex == 1 && puedeContinuar);
    }

    void UpdateSubMenuControlesVisuals()
    {
        controlTeclado.SetActive(subMenuIndex == 0);
        controlController.SetActive(subMenuIndex == 1);
    }

    void PlayOptionChangeSound()
    {
        if (cambioOpcionSound != null) cambioOpcionSound.Play();
    }

    void PlayConfirmationSound()
    {
        if (confirmacionSound != null) confirmacionSound.Play();
    }

    void EntrarSubMenuPartida()
    {
        inSubMenuPartida = true;
        subMenuIndex = 0;

        opcionJuegoVacio.SetActive(true);
        nuevaPartida.SetActive(true);
        continuarPartida.SetActive(true);

        UpdateSubMenuPartidaVisuals();
    }

    void SalirSubMenuPartida()
    {
        inSubMenuPartida = false;
        opcionJuegoVacio.SetActive(false);
        nuevaPartida.SetActive(false);
        continuarPartida.SetActive(false);

        UpdateMenuVisuals();
    }

    void EntrarSubMenuControles()
    {
        inSubMenuControles = true;
        subMenuIndex = 0;
        controlTeclado.SetActive(true);
        controlController.SetActive(false);
        UpdateSubMenuControlesVisuals();
    }

    void SalirSubMenuControles()
    {
        inSubMenuControles = false;
        controlTeclado.SetActive(false);
        controlController.SetActive(false);
        UpdateMenuVisuals();
    }

    bool SaveValido()
    {
        try
        {
            string[] lineas = File.ReadAllLines(rutaArchivo);
            if (lineas.Length != 7) return false;
            if (!lineas[0].StartsWith("Scene")) return false;

            for (int i = 1; i <= 6; i++)
            {
                if (!float.TryParse(lineas[i], NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    return false;
            }
            return true;
        }
        catch
        {
            return false;
        }
    }

    void CrearNuevoSave()
    {
        string contenido = "Scene1\n4.0\n-1.3\n5.4\n0.0\n180.0\n0.0";
        File.WriteAllText(rutaArchivo, contenido);
    }

    void ContinuarPartida()
    {
        try
        {
            string[] lineas = File.ReadAllLines(rutaArchivo);
            if (lineas.Length >= 1 && lineas[0].StartsWith("Scene"))
            {
                string numeroEscena = lineas[0].Replace("Scene", "").Trim();
                if (int.TryParse(numeroEscena, out int escena))
                {
                    StartCoroutine(FadeOutAndChangeScene(escena));
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error al intentar continuar la partida: " + ex.Message);
            SalirSubMenuPartida();
        }
    }

    IEnumerator FadeOutAndChangeScene(int sceneIndex)
    {
        isTransitioning = true;
        float alpha = 0f;
        float volume = musica.volume;

        if (fadeImage != null && !fadeImage.gameObject.activeInHierarchy)
            fadeImage.gameObject.SetActive(true);

        while (alpha < 1f)
        {
            alpha += Time.deltaTime * fadeSpeed;
            volume -= Time.deltaTime * fadeMusicSpeed;

            if (fadeImage != null)
            {
                Color c = fadeImage.color;
                c.a = Mathf.Clamp01(alpha);
                fadeImage.color = c;
            }

            if (musica != null) musica.volume = Mathf.Clamp01(volume);
            yield return null;
        }
        SceneManager.LoadScene(sceneIndex);
    }

    IEnumerator FadeOutAndExitGame()
    {
        isTransitioning = true;
        float alpha = 0f;
        float volume = musica.volume;

        if (fadeImage != null && !fadeImage.gameObject.activeInHierarchy)
            fadeImage.gameObject.SetActive(true);

        while (alpha < 1f)
        {
            alpha += Time.deltaTime * fadeSpeed;
            volume -= Time.deltaTime * fadeMusicSpeed;

            if (fadeImage != null)
            {
                Color c = fadeImage.color;
                c.a = Mathf.Clamp01(alpha);
                fadeImage.color = c;
            }

            if (musica != null) musica.volume = Mathf.Clamp01(volume);
            yield return null;
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
