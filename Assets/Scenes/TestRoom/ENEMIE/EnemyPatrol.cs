using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrulla")]
    public Transform[] patrolPoints;
    public float waitTime = 2f;

    [Header("Hitbox")]
    public Collider hitbox1;

    [Header("Colliders a desactivar al morir")]
    public Collider[] collidersToDisable;

    [Header("Vida")]
    public int maxHits = 3;
    public float damageStopTime = 0.5f;
    public float damageCooldown = 0.5f;
    public AudioSource DamageRecibe; 

    [Header("Detección y persecución")]
    public Transform target; // Jugador
    public float detectionRadius = 5f; // Radio inicial
    private float chaseRadius; // Radio extendido cuando ya está persiguiendo
    public float chaseSpeed = 3.5f; // Velocidad cuando persigue
    public float patrolSpeed = 2f; // Velocidad en patrulla

    private int currentPointIndex = 0;
    private bool isWaiting = false;
    private bool isDead = false;
    private bool isDamaged = false;
    private bool isChasing = false;

    private int currentHits = 0;
    private Animator animator;
    private NavMeshAgent agent;
    private float lastDamageTime = -999f;

    private Coroutine waitCoroutine = null; // Para guardar la referencia de la corutina

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent == null)
            Debug.LogError("No se encontró un NavMeshAgent en " + gameObject.name);

        animator = GetComponent<Animator>();
        if (animator == null)
            Debug.LogWarning("No se encontró un Animator en " + gameObject.name);

        chaseRadius = detectionRadius * 2;

        SetIdle();

        if (hitbox1 != null)
            hitbox1.isTrigger = true;

        if (patrolPoints.Length > 0)
        {
            transform.position = patrolPoints[0].position;
            currentPointIndex = 1 % patrolPoints.Length;
            GoToNextPoint();
        }
    }

    void Update()
    {
        if (isDead || isDamaged) return;
        if (target == null) return;

        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        if (!isChasing)
        {
            // Detecta al jugador dentro del radio normal
            if (distanceToTarget <= detectionRadius)
            {
                isChasing = true;
                agent.speed = chaseSpeed;

                // Cancelar espera si estaba esperando
                if (isWaiting && waitCoroutine != null)
                {
                    StopCoroutine(waitCoroutine);
                    isWaiting = false;
                    agent.isStopped = false;
                }
            }
        }
        else
        {
            // Si ya lo está persiguiendo, solo lo deja si sale del radio extendido
            if (distanceToTarget > chaseRadius)
            {
                isChasing = false;
                agent.speed = patrolSpeed;
                GoToNextPoint();
            }
        }

        if (isChasing)
        {
            // Perseguir al jugador
            agent.SetDestination(target.position);
            SetWalking();
        }
        else
        {
            // Patrullar
            if (patrolPoints.Length < 2 || isWaiting) return;

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                SetIdle();
                if (waitCoroutine == null)
                    waitCoroutine = StartCoroutine(WaitAndMove());
            }
            else
            {
                SetWalking();
            }
        }
    }

    IEnumerator WaitAndMove()
    {
        isWaiting = true;
        agent.isStopped = true;
        yield return new WaitForSeconds(waitTime);
        agent.isStopped = false;
        GoToNextPoint();
        isWaiting = false;
        waitCoroutine = null;
    }

    void GoToNextPoint()
    {
        if (patrolPoints.Length == 0) return;
        agent.SetDestination(patrolPoints[currentPointIndex].position);
        currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
    }

    void SetWalking()
    {
        animator.SetBool("Walk", true);
        animator.SetBool("IDLE", false);
    }

    void SetIdle()
    {
        animator.SetBool("Walk", false);
        animator.SetBool("IDLE", true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hitbox1 != null && other.gameObject.name == "Katana" && !isDead)
        {
            if (Time.time - lastDamageTime < damageCooldown) return;

            lastDamageTime = Time.time;
            currentHits++;
            DamageRecibe.Play();

            if (currentHits < maxHits)
            {
                StartCoroutine(DamageRoutine());
            }
            else
            {
                Die();
            }
        }
    }

    IEnumerator DamageRoutine()
    {
        isDamaged = true;
        agent.isStopped = true;

        animator.SetBool("Walk", false);
        animator.SetBool("IDLE", false);
        animator.SetBool("Damage", true);

        yield return new WaitForSeconds(damageStopTime);

        animator.SetBool("Damage", false);
        isDamaged = false;

        if (!isDead)
            agent.isStopped = false;
    }

    void Die()
    {
        isDead = true;
        agent.isStopped = true;

        animator.SetBool("Walk", false);
        animator.SetBool("IDLE", false);
        animator.SetBool("Death", true);

        // Apagar colliders
        foreach (Collider col in collidersToDisable)
        {
            if (col != null)
                col.enabled = false;
        }

        Debug.Log(gameObject.name + " ha muerto.");
    }
}
