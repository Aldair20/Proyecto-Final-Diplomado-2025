using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loader : MonoBehaviour
{
    void Start()
    {
        // Revisar si hay escenas pendientes por cargar
        if (PlayerPrefs.HasKey("Scene1") && PlayerPrefs.HasKey("Scene2"))
        {
            int s1 = PlayerPrefs.GetInt("Scene1");
            int s2 = PlayerPrefs.GetInt("Scene2");

            // Limpiar los PlayerPrefs
            PlayerPrefs.DeleteKey("Scene1");
            PlayerPrefs.DeleteKey("Scene2");

            // Cargar las dos escenas aditivamente
            StartCoroutine(LoadAdditionalScenes(s1, s2));
        }
        else
        {
            // Carga inicial: cargar una aleatoria por primera vez
            int randomScene = Random.Range(1, 4);
            SceneManager.LoadSceneAsync(randomScene, LoadSceneMode.Additive);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Reiniciando escena 0 y cargando nuevas aleatorias...");

            // Elegir 2 escenas aleatorias distintas del 1 al 3
            List<int> options = new List<int> { 1, 2, 3 };
            int first = options[Random.Range(0, options.Count)];
            options.Remove(first);
            int second = options[Random.Range(0, options.Count)];

            // Guardar en PlayerPrefs para recuperarlas luego del reinicio
            PlayerPrefs.SetInt("Scene1", first);
            PlayerPrefs.SetInt("Scene2", second);
            PlayerPrefs.Save();

            // Recargar escena 0 completamente
            SceneManager.LoadScene(0, LoadSceneMode.Single);
        }
    }

    IEnumerator LoadAdditionalScenes(int s1, int s2)
    {
        AsyncOperation load1 = SceneManager.LoadSceneAsync(s1, LoadSceneMode.Additive);
        AsyncOperation load2 = SceneManager.LoadSceneAsync(s2, LoadSceneMode.Additive);

        yield return new WaitUntil(() => load1.isDone && load2.isDone);

        Debug.Log($"Escenas cargadas tras reinicio: 0, {s1}, {s2}");
    }
}
