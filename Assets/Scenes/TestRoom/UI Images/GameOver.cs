using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;

public class GameOverController : MonoBehaviour
{
    [Header("Referencias Visuales")]
    public RectTransform blackTop;
    public RectTransform blackBottom;
    public Image gameOverImage;

    [Header("Configuración Visual")]
    public float cooldownAntesGameOver = 1f;
    public float velocidadTranslacion = 300f;
    public float velocidadTransparencia = 1.5f;

    [Header("Referencias Audio")]
    public AudioSource audioSoundtrack;
    public AudioSource audioGameOver;
    public float velocidadFadeOutMusica = 3f;

    [Header("Script de pausa")]
    public MonoBehaviour scriptPausa;

    private Vector2 posInicialTop;
    private Vector2 posInicialBottom;
    private bool gameOverIniciado = false;

    void Start()
    {
        posInicialTop = blackTop.anchoredPosition;
        posInicialBottom = blackBottom.anchoredPosition;

        // Aseguramos que la imagen esté oculta
        Color imgColor = gameOverImage.color;
        imgColor.a = 0f;
        gameOverImage.color = imgColor;
    }

    public void ActivarGameOver()
    {
        if (!gameOverIniciado)
        {
            StartCoroutine(IniciarGameOver());
        }
    }

    private IEnumerator IniciarGameOver()
    {
        gameOverIniciado = true;

        // Desactivar pausa
        if (scriptPausa != null)
            scriptPausa.enabled = false;

        // Fade out de soundtrack mientras reproducimos game over
        if (audioSoundtrack != null)
            StartCoroutine(FadeOutAudio(audioSoundtrack, velocidadFadeOutMusica));

        if (audioGameOver != null)
            audioGameOver.Play();
		yield return new WaitForSeconds(cooldownAntesGameOver);

        // Movimiento de paneles hacia el centro
        Vector2 targetTop = posInicialTop + new Vector2(0, -750f);
        Vector2 targetBottom = posInicialBottom + new Vector2(0, 750f);

        while (Vector2.Distance(blackTop.anchoredPosition, targetTop) > 0.5f ||
               Vector2.Distance(blackBottom.anchoredPosition, targetBottom) > 0.5f)
        {
            blackTop.anchoredPosition = Vector2.MoveTowards(blackTop.anchoredPosition, targetTop, velocidadTranslacion * Time.deltaTime);
            blackBottom.anchoredPosition = Vector2.MoveTowards(blackBottom.anchoredPosition, targetBottom, velocidadTranslacion * Time.deltaTime);
            yield return null;
        }

        // Fade in de la imagen Game Over
        while (gameOverImage.color.a < 1f)
        {
            Color imgColor = gameOverImage.color;
            imgColor.a += velocidadTransparencia * Time.deltaTime;
            gameOverImage.color = imgColor;
            yield return null;
        }

        // Espera 2 segundos con la imagen visible
        yield return new WaitForSeconds(2f);

        // Fade out de la imagen Game Over
        while (gameOverImage.color.a > 0f)
        {
            Color imgColor = gameOverImage.color;
            imgColor.a -= velocidadTransparencia * Time.deltaTime;
            gameOverImage.color = imgColor;
            yield return null;
        }

        // Leer el save.txt y cargar la escena guardada
        CargarEscenaDesdeArchivo();
    }

    private IEnumerator FadeOutAudio(AudioSource audioSource, float fadeSpeed)
    {
        float volInicial = audioSource.volume;
        while (audioSource.volume > 0f)
        {
            audioSource.volume -= fadeSpeed * Time.deltaTime;
            yield return null;
        }
        audioSource.Stop();
        audioSource.volume = volInicial; // restaurar volumen para la próxima vez
    }

    private void CargarEscenaDesdeArchivo()
    {
        string ruta = Path.Combine(Application.persistentDataPath, "save.txt");
        if (File.Exists(ruta))
        {
            string[] lineas = File.ReadAllLines(ruta);
            if (lineas.Length > 0 && lineas[0].StartsWith("Scene"))
            {
                string numeroStr = lineas[0].Replace("Scene", "").Trim();
                if (int.TryParse(numeroStr, out int numeroEscena))
                {
                    SceneManager.LoadScene(numeroEscena);
                }
                else
                {
                    Debug.LogError("No se pudo interpretar el número de escena en save.txt");
                }
            }
        }
        else
        {
            Debug.LogError("No se encontró el archivo save.txt");
        }
    }
}
