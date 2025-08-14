using UnityEngine;
using UnityEngine.UI;

public class FundidoNegro : MonoBehaviour
{
    public Image pantallaNegra; // Imagen con canal alfa
    public float velocidadDesvanecimiento = 1f; // Qué tan rápido se desvanece (1 = en 1 segundo)
    public AudioSource audioSource; // Audio a reproducir sincronizado

    private float alfaActual = 1f;
    private bool desvaneciendo = true;

    void Start()
    {
        if (pantallaNegra != null)
        {
            Color color = pantallaNegra.color;
            color.a = 1f;
            pantallaNegra.color = color;
        }

        if (audioSource != null)
        {
            audioSource.volume = 0f; // Empieza en silencio
            audioSource.Play();
        }
    }

    void Update()
    {
        if (!desvaneciendo) return;

        alfaActual -= Time.deltaTime * velocidadDesvanecimiento;
        alfaActual = Mathf.Clamp01(alfaActual);

        if (pantallaNegra != null)
        {
            Color color = pantallaNegra.color;
            color.a = alfaActual;
            pantallaNegra.color = color;
        }

        if (audioSource != null)
        {
            audioSource.volume = Mathf.Lerp(0f, 0.3f, 1f - alfaActual);
        }

        if (alfaActual <= 0f)
        {
            if (pantallaNegra != null)
                pantallaNegra.gameObject.SetActive(false);

            gameObject.SetActive(false); // Se apaga este script
        }
    }
}
