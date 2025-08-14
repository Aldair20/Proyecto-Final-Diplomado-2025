using System.Collections;
using UnityEngine;

public class MenuPrincipalAnimator : MonoBehaviour
{
    [Header("Objetos de UI")]
    public Transform tituloUI;
    public Transform[] elementosUI; // letrasNegras, cuadroSelector, jugar, config, salir
    public Transform camaraPrincipal;

    [Header("Duraciones")]
    public float duracionCamara = 1.5f;
    public float duracionTitulo = 1.5f;
    public float duracionOpciones = 1.2f;

    [Header("Controlador del Menú")]
    public MenuController menuController; // Referencia al script que controla el menú

    private Material tituloMaterial;
    private Vector3[] posicionesFinales;

    void Start()
    {
        // Apagar el script del menú al inicio
        if (menuController != null)
            menuController.enabled = false;

        // Guardar posiciones finales de los elementos UI
        posicionesFinales = new Vector3[elementosUI.Length];
        for (int i = 0; i < elementosUI.Length; i++)
        {
            posicionesFinales[i] = elementosUI[i].position;
            // Moverlos temporalmente 975 unidades a la derecha
            elementosUI[i].position += new Vector3(975f, 0f, 0f);
        }

        // Obtener material del título y ponerle alpha 0
        Renderer rend = tituloUI.GetComponent<Renderer>();
        if (rend != null)
        {
            tituloMaterial = rend.material;
            SetAlphaTitulo(0f);
        }

        // Iniciar flujo
        StartCoroutine(AnimacionMenu());
    }

    IEnumerator AnimacionMenu()
    {
        // PASO 1 - Mover cámara hacia abajo
        Vector3 camaraInicio = camaraPrincipal.position;
        Vector3 camaraDestino = camaraInicio + new Vector3(0f, -1.81f, 0f);

        float t1 = 0f;
        while (t1 < 1f)
        {
            t1 += Time.deltaTime / duracionCamara;
            camaraPrincipal.position = Vector3.Lerp(camaraInicio, camaraDestino, Mathf.SmoothStep(0, 1, t1));
            yield return null;
        }

        // PASO 2 - Animar título
        Vector3 escalaInicial = new Vector3(0f, 0f, 0f);
        Vector3 escalaFinal = new Vector3(0.40f, 0.61f, 0f);
        Quaternion rotInicial = Quaternion.Euler(0f, 0f, -150f);
        Quaternion rotFinal = Quaternion.Euler(0f, 0f, 0f);

        float t2 = 0f;
        while (t2 < 1f)
        {
            t2 += Time.deltaTime / duracionTitulo;
            float smooth = Mathf.SmoothStep(0, 1, t2);

            tituloUI.localScale = Vector3.Lerp(escalaInicial, escalaFinal, smooth);
            tituloUI.localRotation = Quaternion.Slerp(rotInicial, rotFinal, smooth);

            if (tituloMaterial != null)
            {
                SetAlphaTitulo(Mathf.Lerp(0f, 1f, smooth));
            }

            yield return null;
        }

        // PASO 3 - Animar elementos UI hacia su posición final
        Vector3[] posicionesInicio = new Vector3[elementosUI.Length];
        for (int i = 0; i < elementosUI.Length; i++)
        {
            posicionesInicio[i] = elementosUI[i].position;
        }

        float t3 = 0f;
        while (t3 < 1f)
        {
            t3 += Time.deltaTime / duracionOpciones;
            float smooth = Mathf.SmoothStep(0, 1, t3);

            for (int i = 0; i < elementosUI.Length; i++)
            {
                elementosUI[i].position = Vector3.Lerp(posicionesInicio[i], posicionesFinales[i], smooth);
            }

            yield return null;
        }

        // Activar el controlador de menú y desactivar este script
        if (menuController != null)
            menuController.enabled = true;

        this.enabled = false; // Desactivarse a sí mismo
    }

    void SetAlphaTitulo(float alpha)
    {
        if (tituloMaterial.HasProperty("_Color"))
        {
            Color c = tituloMaterial.color;
            c.a = alpha;
            tituloMaterial.color = c;
        }
    }
}
