using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    [Header("UI del menú de pausa")]
    public GameObject pantallaNegra;
    public Image imagenNegra;
    public GameObject fondoPausa;
    public GameObject bordePausa;
    public GameObject opcion1;
    public GameObject opcion2;
    public GameObject opcion3;

    [Header("Submenú controles")]
    public GameObject controlTeclado;
    public GameObject controlController;

    [Header("Audio")]
    public AudioSource sonidoMovimiento;
    public AudioSource musicaFondo;

    private bool isPaused = false;
    private bool isTransitioning = false;
    private bool menuDisponible = false;
    private int opcionActual = 1;
    private bool enSubMenu = false;
    private bool enTeclado = true; // true = teclado, false = controller

    private float cooldown = 0.3f;
    private float tiempoUltimoMovimiento = -999f;
    private float tiempoUltimaPausa = -999f;

    void Start()
    {
        DesactivarTodo();
    }

    void Update()
    {
        if (Input.GetButtonDown("Pause") && Time.unscaledTime - tiempoUltimaPausa > cooldown)
        {
            TogglePause();
            isTransitioning = true;
            tiempoUltimaPausa = Time.unscaledTime;
        }

        if (!isPaused || !menuDisponible) return;

        if (enSubMenu)
        {
            ManejarSubMenu();
        }
        else
        {
            ManejarMenuPrincipal();
        }
    }

    void ManejarMenuPrincipal()
    {
        float verticalInput = Input.GetAxisRaw("Vertical");
        if (verticalInput != 0 && Time.unscaledTime - tiempoUltimoMovimiento > cooldown && isTransitioning)
        {
            if (verticalInput > 0)
                opcionActual = opcionActual == 1 ? 3 : opcionActual - 1;
            else if (verticalInput < 0)
                opcionActual = opcionActual == 3 ? 1 : opcionActual + 1;

            ActualizarOpciones();
            ReproducirSonido();
            tiempoUltimoMovimiento = Time.unscaledTime;
        }

        if (Input.GetButtonDown("ATK") && Time.unscaledTime - tiempoUltimoMovimiento > cooldown)
        {
            switch (opcionActual)
            {
                case 1: // Reanudar
                    ReproducirSonido();
                    TogglePause();
                    break;

                case 2: // Submenú controles
                    ReproducirSonido();
                    ActivarSubMenu();
                    break;

                case 3: // Salir
                    isTransitioning = false;
                    StartCoroutine(FundidoNegroYSalir());
                    break;
            }

            tiempoUltimoMovimiento = Time.unscaledTime;
        }
    }

    void ManejarSubMenu()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        if (horizontalInput != 0 && Time.unscaledTime - tiempoUltimoMovimiento > cooldown)
        {
            enTeclado = !enTeclado; // Alterna entre teclado y controller
            ActualizarSubMenu();
            ReproducirSonido();
            tiempoUltimoMovimiento = Time.unscaledTime;
        }

        if ((Input.GetButtonDown("ATK") || Input.GetButtonDown("Jump")) &&
            Time.unscaledTime - tiempoUltimoMovimiento > cooldown)
        {
            ReproducirSonido();
            SalirSubMenu();
            tiempoUltimoMovimiento = Time.unscaledTime;
        }
    }

    void ActivarSubMenu()
    {
        enSubMenu = true;
        enTeclado = true;
        controlTeclado.SetActive(true);
        controlController.SetActive(false);
    }

    void SalirSubMenu()
    {
        enSubMenu = false;
        controlTeclado.SetActive(false);
        controlController.SetActive(false);
        opcionActual = 1; // Vuelve a la opción 1 por defecto
        ActualizarOpciones();
    }

    void ActualizarSubMenu()
    {
        controlTeclado.SetActive(enTeclado);
        controlController.SetActive(!enTeclado);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        ReproducirSonido();

        if (isPaused)
        {
            Time.timeScale = 0f;
            ActivarMenuPausa();

            if (musicaFondo != null && musicaFondo.isPlaying)
                musicaFondo.Pause();
        }
        else
        {
            Time.timeScale = 1f;
            DesactivarTodo();

            if (musicaFondo != null)
                musicaFondo.UnPause();
        }
    }

    void ActivarMenuPausa()
    {
        pantallaNegra.SetActive(true);
        fondoPausa.SetActive(true);
        bordePausa.SetActive(true);

        opcionActual = 1;
        ActualizarOpciones();
        menuDisponible = false;
        StartCoroutine(DesactivarPantallaNegraDespuesDeUnSegundo());
    }

    IEnumerator DesactivarPantallaNegraDespuesDeUnSegundo()
    {
        yield return new WaitForSecondsRealtime(1f);
        pantallaNegra.SetActive(false);
        menuDisponible = true;
    }

    void ActualizarOpciones()
    {
        opcion1.SetActive(opcionActual == 1);
        opcion2.SetActive(opcionActual == 2);
        opcion3.SetActive(opcionActual == 3);
    }

    void DesactivarTodo()
    {
        pantallaNegra.SetActive(false);
        fondoPausa.SetActive(false);
        bordePausa.SetActive(false);
        opcion1.SetActive(false);
        opcion2.SetActive(false);
        opcion3.SetActive(false);
        controlTeclado.SetActive(false);
        controlController.SetActive(false);
    }

    void ReproducirSonido()
    {
        if (sonidoMovimiento != null)
            sonidoMovimiento.Play();
    }

    IEnumerator FundidoNegroYSalir()
    {
        ReproducirSonido();

        pantallaNegra.SetActive(true);
        imagenNegra.color = new Color(0, 0, 0, 0);

        float duracion = 1.5f;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            float alpha = Mathf.Lerp(0, 1, tiempo / duracion);
            imagenNegra.color = new Color(0, 0, 0, alpha);

            Time.timeScale = 1f;
            tiempo += Time.unscaledDeltaTime;
            Time.timeScale = 0f;

            yield return null;
        }

        Time.timeScale = 1f;
        imagenNegra.color = new Color(0, 0, 0, 1f);
        SceneManager.LoadScene(0);
    }
}
