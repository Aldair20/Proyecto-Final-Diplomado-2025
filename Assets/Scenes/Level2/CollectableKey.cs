using UnityEngine;

public class CollectableKey : MonoBehaviour
{
    [Header("Movimiento flotante")]
    public float floatAmplitude = 0.25f; // Altura del movimiento
    public float floatFrequency = 1f; // Velocidad del movimiento
    private Vector3 startPos;

    [Header("Referencia al jugador")]
    public CharacterController player; // Arrastra aquí el CharacterController del jugador

    public static int LLaves = 0; // Variable accesible por otros scripts

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Animación senoidal
        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Detecta si el objeto que entra es el CharacterController
        if (other.GetComponent<CharacterController>() == player)
        {
            LLaves++;
            Debug.Log("Llaves actuales: " + LLaves);
            gameObject.SetActive(false); // "Recoge" el objeto
        }
    }
}
