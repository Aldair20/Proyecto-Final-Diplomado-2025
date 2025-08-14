using UnityEngine;

public class KeyDoor : MonoBehaviour
{
    [Header("Referencias")]
    public CharacterController player; // Jugador
    public GameObject ColliderBloqueo;
    public GameObject ColliderDamage;
    public GameObject Laser;

    private bool playerInRange = false;

    void Update()
    {
        if (playerInRange && Input.GetButtonDown("Interactive"))
        {
            if (CollectableKey.LLaves >= 1)
            {
                CollectableKey.LLaves--;
                Debug.Log("Llaves restantes: " + CollectableKey.LLaves);

                // Desactivar objetos
                if (ColliderBloqueo != null) ColliderBloqueo.SetActive(false);
                if (ColliderDamage != null) ColliderDamage.SetActive(false);
                if (Laser != null) Laser.SetActive(false);
            }
            else
            {
                Debug.Log("No tienes llaves suficientes.");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() == player)
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() == player)
        {
            playerInRange = false;
        }
    }
}
