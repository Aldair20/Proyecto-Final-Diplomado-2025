using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;

public class FinalFadeController : MonoBehaviour
{
    [Header("Referencias")]
    public Image imagenFade;          // La imagen UI para el fade (debe tener color con alfa 1 inicial)
    public AudioSource musica;        // El audio source de la música a controlar

    [Header("Configuración")]
    public float velocidadFade = 1f;  // Velocidad del fade (alfa y volumen)
    public float tiempoEspera = 2f;   // Segundos que mantiene alfa en 0 antes del fade in

    private void Start()
    {
        if (imagenFade == null)
        {
            Debug.LogError("No asignaste la imagen para el fade.");
            return;
        }
        if (musica == null)
        {
            Debug.LogError("No asignaste el AudioSource para la música.");
            return;
        }

        // Comenzamos con imagen visible (alfa=1) y musica volumen 0
        Color c = imagenFade.color;
        c.a = 1f;
        imagenFade.color = c;

        musica.volume = 0f;
        musica.Play();

        StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        // FADE OUT: alfa 1->0 y volumen 0->0.7
        yield return StartCoroutine(FadeImageAndAudio(1f, 0f, 0f, 0.5f));

        // Mantener alfa 0 (imagen invisible)
        yield return new WaitForSeconds(tiempoEspera);

        // Guardar nuevo save.txt con los datos indicados
        GuardarNuevoSave();

        // FADE IN: alfa 0->1 y volumen 0.7->0
        yield return StartCoroutine(FadeImageAndAudio(0f, 1f, 0.5f, 0f));

        // Cargar escena 0
        SceneManager.LoadScene(0);
    }

    private IEnumerator FadeImageAndAudio(float alfaInicio, float alfaFin, float volumenInicio, float volumenFin)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * velocidadFade;

            // Lerp alfa imagen
            float alfa = Mathf.Lerp(alfaInicio, alfaFin, t);
            Color c = imagenFade.color;
            c.a = alfa;
            imagenFade.color = c;

            // Lerp volumen audio
            musica.volume = Mathf.Lerp(volumenInicio, volumenFin, t);

            yield return null;
        }

        // Asegurar valores finales exactos
        Color cFinal = imagenFade.color;
        cFinal.a = alfaFin;
        imagenFade.color = cFinal;
        musica.volume = volumenFin;
    }

    private void GuardarNuevoSave()
    {
        string ruta = Path.Combine(Application.persistentDataPath, "save.txt");

        string contenido = "Scene1\n4.0\n-1.3\n5.4\n0.0\n180.0\n0.0";

        try
        {
            File.WriteAllText(ruta, contenido);
            Debug.Log("Archivo de guardado actualizado en: " + ruta);
        }
        catch (IOException e)
        {
            Debug.LogError("Error al guardar el archivo: " + e.Message);
        }
    }
}
