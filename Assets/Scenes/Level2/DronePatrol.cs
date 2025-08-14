using UnityEngine;
using System.Collections;

public class DronePatrol : MonoBehaviour
{
    [Header("Patrulla")]
    public Transform[] patrolPoints;
    public float moveSpeed = 3f;
    public float waitTime = 2f;

    [Header("Hitbox")]
    public Collider hitbox1;

    [Header("Levitación")]
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 2f;

    private int currentPointIndex = 0;
    private bool isWaiting = false;
    private bool isDead = false;
    private bool isEscaping = false;

    private Vector3 startPos;

    void Start()
    {
        if (patrolPoints.Length > 0)
        {
            transform.position = patrolPoints[0].position;
            currentPointIndex = 1 % patrolPoints.Length;
        }

        startPos = transform.position;

        if (hitbox1 != null)
            hitbox1.isTrigger = true;
    }

    void Update()
    {
        if (isDead)
        {
            // Rotación salvaje en ambas fases de la muerte
            transform.Rotate(
                Random.Range(200f, 400f) * Time.deltaTime,
                Random.Range(200f, 400f) * Time.deltaTime,
                Random.Range(200f, 400f) * Time.deltaTime
            );

            if (!isEscaping)
            {
                // Levita mientras está dañado
                float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            }
            else
            {
                // Sube mientras sigue rotando
                transform.position += Vector3.up * Time.deltaTime * 2f;
            }

            return;
        }

        // Movimiento de patrulla
        if (patrolPoints.Length >= 2 && !isWaiting)
        {
            Vector3 targetPosition = patrolPoints[currentPointIndex].position;
            Vector3 direction = targetPosition - transform.position;
            direction.y = 0;

            if (direction.magnitude > 0.1f)
            {
                transform.position += direction.normalized * moveSpeed * Time.deltaTime;

                if (direction != Vector3.zero)
                {
                    Quaternion lookRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
                }
            }
            else
            {
                StartCoroutine(WaitAndMove());
            }
        }

        // Flotación constante incluso al esperar
        float newYNormal = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newYNormal, transform.position.z);
    }

    IEnumerator WaitAndMove()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        isWaiting = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hitbox1 != null && other.gameObject.name == "Katana" && !isDead)
        {
            StartCoroutine(DeathSequence());
        }
    }

    IEnumerator DeathSequence()
    {
        isDead = true;

        if (hitbox1 != null)
            hitbox1.enabled = false;

        // 1 segundo de rotación + flotación
        yield return new WaitForSeconds(1f);

        // Empieza a subir pero sigue rotando salvajemente
        isEscaping = true;
        yield return new WaitForSeconds(2f);

        gameObject.SetActive(false);
    }
}
