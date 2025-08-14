using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class IntroCinematica : MonoBehaviour
{
    [Header("Referencias")]
    public Transform centerBody;
    public Image pantallaNegra;
    public AudioSource musicaFondo;
    public Animator animator;
    public TextMeshProUGUI dialogoTMP;

    [Header("Parámetros")]
    public float duracionFade = 2f;
    public float duracionMovimiento = 3f;
    public float alturaInicial = 5f;
    public float ajusteAlturaFinal = 0.09f;
    public float rotacionFinalY = 180f;
    public float volumenFinal = 0.15f;
    public float duracionAjusteFinal = 1f;
    public float esperaAntesDeAjuste = 1f;
    public float esperaAntesRotacion360 = 3f;
    public float duracionRotacion360 = 2f;
    public float inicioFadeNegroEnGrados = 240f;

    [Header("Diálogo")]
    public string textoDialogo = "¿Qué?... ¿Dónde estoy?";
    public float velocidadEscritura = 0.05f;
    public float pausaEntrePuntos = 0.3f; // pausa para los tres puntos
    public float tiempoEsperaDespues = 2f;
    public float duracionFadeTexto = 1f;

    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;

    private void Start()
    {
        posicionOriginal = centerBody.position;
        rotacionOriginal = centerBody.rotation;
        centerBody.position += Vector3.up * alturaInicial;

        if (musicaFondo != null)
        {
            musicaFondo.volume = 0f;
            musicaFondo.Play();
        }

        if (dialogoTMP != null)
        {
            Color c = dialogoTMP.color;
            c.a = 0f;
            dialogoTMP.color = c;
            dialogoTMP.text = "";
        }

        StartCoroutine(InicioCinematica());
    }

    IEnumerator InicioCinematica()
    {
        // Fade negro + volumen
        float t = 0f;
        Color colorOriginal = pantallaNegra.color;

        while (t < 1f)
        {
            t += Time.deltaTime / duracionFade;
            t = Mathf.Clamp01(t);

            float alpha = Mathf.Lerp(1f, 0f, t);
            pantallaNegra.color = new Color(colorOriginal.r, colorOriginal.g, colorOriginal.b, alpha);

            if (musicaFondo != null)
                musicaFondo.volume = Mathf.Lerp(0f, volumenFinal, t);

            yield return null;
        }

        pantallaNegra.gameObject.SetActive(false);

        // Movimiento inicial
        Vector3 inicioPos = centerBody.position;
        Quaternion inicioRot = centerBody.rotation;

        float tiempo = 0f;
        while (tiempo < duracionMovimiento)
        {
            float tMov = tiempo / duracionMovimiento;
            float suavizado = Mathf.SmoothStep(0f, 1f, tMov);

            centerBody.position = Vector3.Lerp(inicioPos, posicionOriginal, suavizado);
            centerBody.rotation = Quaternion.Slerp(inicioRot, rotacionOriginal, suavizado);

            tiempo += Time.deltaTime;
            yield return null;
        }

        centerBody.position = posicionOriginal;
        centerBody.rotation = rotacionOriginal;

        yield return new WaitForSeconds(esperaAntesDeAjuste);

        // Ajuste suave
        Vector3 posFinal = centerBody.position + new Vector3(0f, ajusteAlturaFinal, 0f);
        Quaternion rotFinalAjuste = Quaternion.Euler(centerBody.eulerAngles + new Vector3(0f, rotacionFinalY, 0f));

        float tiempoAjuste = 0f;
        Vector3 posInicioAjuste = centerBody.position;
        Quaternion rotInicioAjuste = centerBody.rotation;

        while (tiempoAjuste < duracionAjusteFinal)
        {
            float tAdj = tiempoAjuste / duracionAjusteFinal;
            float suavizado = Mathf.SmoothStep(0f, 1f, tAdj);

            centerBody.position = Vector3.Lerp(posInicioAjuste, posFinal, suavizado);
            centerBody.rotation = Quaternion.Slerp(rotInicioAjuste, rotFinalAjuste, suavizado);

            tiempoAjuste += Time.deltaTime;
            yield return null;
        }

        centerBody.position = posFinal;
        centerBody.rotation = rotFinalAjuste;

        // Animator
        if (animator != null)
            animator.SetBool("Step1", true);

        yield return new WaitForSeconds(esperaAntesRotacion360);

        // Rotación 360 + fade
        float tiempoRot = 0f;
        float anguloInicio = centerBody.eulerAngles.y;
        pantallaNegra.color = new Color(0f, 0f, 0f, 0f);
        pantallaNegra.gameObject.SetActive(true);

        while (tiempoRot < duracionRotacion360)
        {
            float tRot = tiempoRot / duracionRotacion360;
            float anguloActual = Mathf.Lerp(0f, 360f, tRot);
            float nuevoY = anguloInicio + anguloActual;

            centerBody.rotation = Quaternion.Euler(centerBody.eulerAngles.x, nuevoY, centerBody.eulerAngles.z);

            if (anguloActual >= inicioFadeNegroEnGrados)
            {
                float fadeT = Mathf.InverseLerp(inicioFadeNegroEnGrados, 360f, anguloActual);
                float alpha = Mathf.Lerp(0f, 1f, fadeT);
                pantallaNegra.color = new Color(0f, 0f, 0f, alpha);
            }

            tiempoRot += Time.deltaTime;
            yield return null;
        }

        centerBody.rotation = Quaternion.Euler(centerBody.eulerAngles.x, anguloInicio + 360f, centerBody.eulerAngles.z);
        pantallaNegra.color = new Color(0f, 0f, 0f, 1f);

        // Diálogo
        if (dialogoTMP != null)
        {
            yield return StartCoroutine(MostrarDialogo());
        }

        // Ir a la escena principal
        SceneManager.LoadScene(1);
    }

    IEnumerator MostrarDialogo()
    {
        Color c = dialogoTMP.color;
        c.a = 1f;
        dialogoTMP.color = c;
        dialogoTMP.text = "";

        // Efecto máquina de escribir con pausa para los tres puntos
        foreach (char letra in textoDialogo)
        {
            dialogoTMP.text += letra;

            if (letra == '.')
                yield return new WaitForSeconds(pausaEntrePuntos);
            else
                yield return new WaitForSeconds(velocidadEscritura);
        }

        yield return new WaitForSeconds(tiempoEsperaDespues);

        float t = 0f;
        Color cInicio = dialogoTMP.color;
        while (t < 1f)
        {
            t += Time.deltaTime / duracionFadeTexto;
            dialogoTMP.color = new Color(cInicio.r, cInicio.g, cInicio.b, Mathf.Lerp(cInicio.a, 0f, t));
            yield return null;
        }
    }
}
