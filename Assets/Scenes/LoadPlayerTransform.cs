using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

public class LoadPlayer : MonoBehaviour
{
    public string nombreArchivo = "save.txt";
    public Transform personaje;

    void Start()
    {
        StartCoroutine(CargarPosicion());
    }

    IEnumerator CargarPosicion()
    {
        // Espera un frame para que todo lo demás en Start/Awake termine
        yield return null;

        string ruta = Path.Combine(Application.persistentDataPath, nombreArchivo);

        if (File.Exists(ruta))
        {
            string[] lineas = File.ReadAllLines(ruta);

            if (lineas.Length >= 7)
            {
                CultureInfo formato = CultureInfo.InvariantCulture;

                float x = float.Parse(lineas[1], formato);
                float y = float.Parse(lineas[2], formato);
                float z = float.Parse(lineas[3], formato);

                float rotX = float.Parse(lineas[4], formato);
                float rotY = float.Parse(lineas[5], formato);
                float rotZ = float.Parse(lineas[6], formato);

                personaje.position = new Vector3(x, y, z);
                personaje.eulerAngles = new Vector3(rotX, rotY, rotZ);
            }
            else
            {
                Debug.LogWarning("El archivo no tiene suficientes líneas.");
            }
        }
        else
        {
            Debug.LogWarning("Archivo no encontrado en: " + ruta);
        }
    }
}
