using UnityEngine;
using System.Collections;


[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.81f;
    public float jumpForce = 5f;

    public GameOverController gameOverController;

    public float coyoteTime = 0.1f;
    private float coyoteTimeCounter;

    private CharacterController controller;
    private Vector3 velocity;

    [Header("Rotación del personaje")]
    public float rotationSpeed = 10f;

    private Animator animator;
    private bool jumpRequested = false;
    private bool canJump = true;

    private float gravityMultiplier = 1f;
    private bool isDeadFalling = false;
    private bool isFrozen = false;

    [Header("Agacharse")]
    public float crouchSpeedMultiplier = 0.5f;
    private bool isCrouching = false;

    [Header("Rodar")]
    public float rollDuration = 1.5f;
    public float rollSpeedMultiplier = 1.5f;
    public float rollAnimationTriggerDelay = 0.2f;
    public float rollCooldownTime = 1.5f;

    private bool isRolling = false;
    private bool canRoll = true;
    private Vector3 rollDirection;

    [Header("Correr")]
    public float runSpeedMultiplier = 3.5f;
    private bool isRunning = false;

    [Header("Sistema de Combos")]
    public float comboWindowTime = 0.5f;
    public float attackMovementForce = 1.0f;
    public float attackRotationSpeed = 5f;
    public float finalAttackResetDelay = 1.5f;
    public float attackCooldownBetweenAttacks = 0.5f;

    private int comboStep = 0;
    private float lastAttackTime;
    private bool isAttacking = false;
    private bool waitingForComboReset = false;
    private float comboStartTime = 0f;
    private float timeToReachCombo3 = 0f;
    private Coroutine attackCoroutine;
    private Coroutine resetComboCoroutine;

    [Header("Gestión de Katana (nuevo método)")]
    public GameObject katanaObject;           // katana visual (hija del jugador)
    public Transform handSocket;
    public Transform backSocket;

    // --- NUEVO: punto de spawn (objeto vacío que siempre está en frente del jugador)
    [Tooltip("Transform vacío que siempre está delante del jugador (así el collider aparecerá ahí).")]
    public Transform katanaSpawnPoint;

    // Objeto externo con el collider (colócalo fuera del play area)
    [Tooltip("GameObject que contiene el collider de la katana (no debe ser hijo del jugador).")]
    public GameObject katanaColliderObject;

    // tiempo por defecto (se pueden ajustar en inspector)
    public float katanaSpawnDelay = 0.45f;
    public float katanaActiveTime = 0.18f;

    private Collider katanaColliderComponent;
    private Vector3 katanaColliderOriginalPos;
    private Quaternion katanaColliderOriginalRot;
    private Collider playerCollider;
    private Coroutine spawnKatanaCoroutine;

    [Header("Sistema de Daño")]
    public float damageCooldownTime = 2f;
    public float pushDuration = 0.1f;
    public float pushForce = 5f;
    public int maxHits = 3;
	public AudioSource DamageRecibe; 


    private float lastDamageTime = -Mathf.Infinity;
    private bool isDamaged = false;

    [Header("Shake en daño")]
    public Transform shakeObject;
    public float shakeDuration = 0.2f;
    public float shakeMagnitude = 0.1f;

    [Header("UI Vida")]
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;
    public GameObject damageFrame;

    private int life = 3;
    private Rigidbody rb;
    public float freezeTime = 0.2f;
    public float knockbackForce = 5f;

    private Vector3 originalShakePos;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        animator.SetBool("Fall", false);
        PutKatanaOnBack();

        originalShakePos = shakeObject != null ? shakeObject.localPosition : Vector3.zero;
        if (damageFrame != null) damageFrame.SetActive(false);

        rb = GetComponent<Rigidbody>();

        // fallback: si no asignaste katanaColliderObject, busca por tag "Katana"
        if (katanaColliderObject == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Katana");
            if (found != null) katanaColliderObject = found;
        }

        if (katanaColliderObject != null)
        {
            katanaColliderOriginalPos = katanaColliderObject.transform.position;
            katanaColliderOriginalRot = katanaColliderObject.transform.rotation;
            katanaColliderComponent = katanaColliderObject.GetComponent<Collider>();

            // Mantenerlo inactivo al inicio (fuera del play area)
            katanaColliderObject.SetActive(false);
            if (katanaColliderComponent != null) katanaColliderComponent.enabled = false;
        }

        // Intento obtener un collider del jugador para optional IgnoreCollision
        playerCollider = GetComponent<Collider>();
        if (playerCollider != null && katanaColliderComponent != null)
        {
            Physics.IgnoreCollision(playerCollider, katanaColliderComponent, true);
        }
    }

    void Update()
    {
        if (isFrozen || isDamaged) return;

        bool isGroundedCurrent = controller.isGrounded;

        // gravedad y coyote time
        if (isGroundedCurrent)
        {
            coyoteTimeCounter = coyoteTime;
            if (velocity.y < 0)
            {
                velocity.y = -2f;
                animator.SetBool("Fall", false);
            }
            gravityMultiplier = 1f;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (coyoteTimeCounter < -0.1f && !isGroundedCurrent) animator.SetBool("Fall", true);

        // reset combo por expiración
        if (!isAttacking && comboStep > 0 && Time.time >= lastAttackTime + comboWindowTime && !waitingForComboReset)
        {
            ResetCombo();
        }

        // agacharse
        isCrouching = Input.GetButton("Couch") && !isAttacking && !isRolling && !waitingForComboReset;
        animator.SetBool("Croach", isCrouching);

        // input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 inputVector = new Vector3(horizontal, 0f, vertical).normalized;
        float inputMagnitude = inputVector.magnitude;

        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;
        cameraForward.y = 0;
        cameraRight.y = 0;
        Vector3 moveDirection = (cameraForward * inputVector.z + cameraRight * inputVector.x).normalized;

        // rodar
        if (isCrouching && !isRolling && canRoll && Input.GetButtonDown("Jump") && !isAttacking && !jumpRequested && !waitingForComboReset)
        {
            StartCoroutine(RollRoutine(inputMagnitude, moveDirection));
            StartCoroutine(RollCooldown(rollCooldownTime));
        }

        // correr
        if (!isCrouching && !isRolling && isGroundedCurrent && !jumpRequested && inputMagnitude > 0.1f && !isAttacking && !waitingForComboReset)
            isRunning = Input.GetButton("Run");
        else
            isRunning = false;
        animator.SetBool("Run", isRunning);

        // atacar (combo)
        bool canStartNewCombo = isGroundedCurrent && !jumpRequested && !isCrouching && !isRolling && !isAttacking && !waitingForComboReset;
        bool canChainCombo = comboStep > 0 && Time.time < lastAttackTime + comboWindowTime && !waitingForComboReset;

        if (Input.GetButtonDown("ATK"))
        {
            if (waitingForComboReset) return;

            if (resetComboCoroutine != null)
            {
                StopCoroutine(resetComboCoroutine);
                resetComboCoroutine = null;
            }

            if (comboStep == 0 && canStartNewCombo)
            {
                comboStartTime = Time.time;
                if (attackCoroutine != null) StopCoroutine(attackCoroutine);
                attackCoroutine = StartCoroutine(AttackRoutine());
            }
            else if (canChainCombo)
            {
                if (attackCoroutine != null) StopCoroutine(attackCoroutine);
                attackCoroutine = StartCoroutine(AttackRoutine());
            }
            else if (comboStep != 3 && canStartNewCombo)
            {
                ResetCombo();
                attackCoroutine = StartCoroutine(AttackRoutine());
            }
            else if (comboStep == 3 && !waitingForComboReset)
            {
                ResetCombo();
            }
        }

        // rotaciones
        if (isAttacking)
        {
            if (inputMagnitude > 0.1f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * attackRotationSpeed);
            }
        }
        else if (!isRolling && inputMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }
        else if (isRolling)
        {
            Quaternion targetRot = Quaternion.LookRotation(rollDirection);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }

        // velocidad y movimiento
        float currentSpeed = speed;
        Vector3 currentMoveDir = Vector3.zero;

        if (isAttacking)
        {
            currentSpeed = attackMovementForce;
            currentMoveDir = inputMagnitude > 0.1f ? moveDirection : transform.forward;
        }
        else if (isCrouching)
        {
            currentSpeed *= crouchSpeedMultiplier;
            currentMoveDir = moveDirection;
        }
        else if (isRunning)
        {
            currentSpeed *= runSpeedMultiplier;
            currentMoveDir = moveDirection;
        }
        else if (isRolling)
        {
            currentSpeed = speed * rollSpeedMultiplier;
            currentMoveDir = rollDirection;
        }
        else
        {
            currentMoveDir = moveDirection;
        }

        Vector3 finalMove = currentMoveDir * currentSpeed * inputMagnitude;

        if (!isAttacking && !isRolling)
            controller.Move(finalMove * Time.deltaTime);
        else if (isAttacking)
            controller.Move(currentMoveDir * attackMovementForce * Time.deltaTime);
        else if (isRolling)
            controller.Move(rollDirection * currentSpeed * Time.deltaTime);

        // animator params
        if (animator != null)
        {
            if (isAttacking)
            {
                animator.SetFloat("Speed", 0f);
                animator.SetBool("Run", false);
            }
            else if (!isRolling)
            {
                animator.SetFloat("Speed", inputMagnitude > 0.1f ? 1f : 0f);
            }
            else
            {
                animator.SetFloat("Speed", 0f);
            }
        }

        // salto
        if (Input.GetButtonDown("Jump") && coyoteTimeCounter > 0f && !jumpRequested && canJump && !isCrouching && !isRolling && !isAttacking && !waitingForComboReset)
        {
            StartCoroutine(JumpAfterDelay(0.1f));
        }

        // caida mortal
        if (transform.position.y <= -7.45f && !isDeadFalling)
        {
            animator.SetBool("FallDeath", true);
            gravityMultiplier = 0.0005f;
            isDeadFalling = true;
        }
        if (isDeadFalling && transform.position.y <= -13.8f)
        {
            if (heart1 != null) heart1.SetActive(false);
            if (heart2 != null) heart2.SetActive(false);
            if (heart3 != null) heart3.SetActive(false);
            isFrozen = true;
            velocity = Vector3.zero;
            gameOverController.ActivarGameOver();
            return;
        }

        // aplicar gravedad
        if (!isGroundedCurrent) velocity.y += gravity * gravityMultiplier * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Enemie" && Time.time >= lastDamageTime + damageCooldownTime && !isFrozen)
        {
            Vector3 awayDir = (transform.position - other.transform.position).normalized;
            StartCoroutine(DamageRoutine(awayDir));
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Enemie" && Time.time >= lastDamageTime + damageCooldownTime && !isFrozen)
        {
            Vector3 awayDir = (transform.position - other.transform.position).normalized;
            StartCoroutine(DamageRoutine(awayDir));
        }
    }

    IEnumerator DamageRoutine(Vector3 direction)
    {
        lastDamageTime = Time.time;
		DamageRecibe.Play();
        life--;
        UpdateHearts();

        isFrozen = true;
        isDamaged = true;
        animator.SetBool("Damage", true);

        float elapsed = 0f;
        Vector3 knockDir = (Vector3.up + direction).normalized * knockbackForce;
        while (elapsed < pushDuration)
        {
            controller.Move(knockDir * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        StartCoroutine(ShakeCoroutine());

        animator.SetBool("Damage", false);
        isDamaged = false;
        isFrozen = false;

        if (life <= 0) Die();
    }

    IEnumerator ShakeCoroutine()
    {
        if (damageFrame != null) damageFrame.SetActive(true);

        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;
            if (shakeObject != null) shakeObject.localPosition = originalShakePos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (shakeObject != null) shakeObject.localPosition = originalShakePos;
        if (damageFrame != null && life > 0) damageFrame.SetActive(false);
    }

    IEnumerator AttackRoutine()
    {
        canJump = false;
        isRunning = false;

        if (comboStep < 3) comboStep++;

        if (comboStep == 1)
        {
            comboStartTime = Time.time;
            timeToReachCombo3 = 0f;
        }
        else if (comboStep == 3)
        {
            timeToReachCombo3 = Time.time - comboStartTime;
        }

        GrabKatana();
        animator.SetInteger("Atack", comboStep);

        // --- aquí: trasladamos temporalmente el collider al katanaSpawnPoint
        if (katanaColliderObject != null && katanaSpawnPoint != null)
        {
            // si ya había uno en curso, detenlo para evitar solapes
            if (spawnKatanaCoroutine != null) StopCoroutine(spawnKatanaCoroutine);
            spawnKatanaCoroutine = StartCoroutine(SpawnKatanaAtPoint(katanaSpawnDelay, katanaActiveTime));
        }

        lastAttackTime = Time.time;
        isAttacking = true;

        float attackAnimDuration = 0.5f;
        float blockDuration = Mathf.Max(attackAnimDuration, comboWindowTime + 0.05f);
        yield return new WaitForSeconds(blockDuration);

        isAttacking = false;
        canJump = true;

        if (comboStep == 3)
        {
            float adjustedDelay = CalculateAdjustedFinalResetDelay();
            waitingForComboReset = true;
            if (resetComboCoroutine != null) StopCoroutine(resetComboCoroutine);
            resetComboCoroutine = StartCoroutine(DelayedResetCombo(adjustedDelay));
        }
    }

    // COROUTINE: mueve el collider al punto (sin hacerlo hijo), lo activa, espera, y lo devuelve
    IEnumerator SpawnKatanaAtPoint(float delayBeforeSpawn, float activeTime)
    {
        yield return new WaitForSeconds(delayBeforeSpawn);

        if (katanaColliderObject == null || katanaSpawnPoint == null) yield break;

        // Guardar (de nuevo) la posición original por si cambió
        if (katanaColliderOriginalPos == Vector3.zero)
        {
            katanaColliderOriginalPos = katanaColliderObject.transform.position;
            katanaColliderOriginalRot = katanaColliderObject.transform.rotation;
        }

        // Trasladar y orientar (no es hijo)
        katanaColliderObject.transform.position = katanaSpawnPoint.position;
        katanaColliderObject.transform.rotation = katanaSpawnPoint.rotation;

        katanaColliderObject.SetActive(true);
        if (katanaColliderComponent != null) katanaColliderComponent.enabled = true;

        yield return new WaitForSeconds(activeTime);

        // Desactivar y devolver a su posición original
        if (katanaColliderComponent != null) katanaColliderComponent.enabled = false;
        katanaColliderObject.SetActive(false);

        katanaColliderObject.transform.position = katanaColliderOriginalPos;
        katanaColliderObject.transform.rotation = katanaColliderOriginalRot;
        spawnKatanaCoroutine = null;
    }

    IEnumerator DelayedResetCombo(float delay)
    {
        yield return new WaitForSeconds(delay);
        ResetCombo();
    }

    void ResetCombo()
    {
        comboStep = 0;
        isAttacking = false;
        waitingForComboReset = false;
        animator.SetInteger("Atack", 0);
        PutKatanaOnBack();
        if (resetComboCoroutine != null) StopCoroutine(resetComboCoroutine);
        comboStartTime = 0f;
        timeToReachCombo3 = 0f;
    }

    private float CalculateAdjustedFinalResetDelay()
    {
        if (timeToReachCombo3 <= 0f) return finalAttackResetDelay;

        float idealTime = comboWindowTime * 2f;
        float diff = timeToReachCombo3 - idealTime;
        float delay = finalAttackResetDelay - (diff * 1.5f);
        return Mathf.Clamp(delay, 0.5f, 1.0f);
    }

    void GrabKatana()
    {
        if (katanaObject != null && handSocket != null)
        {
            katanaObject.transform.SetParent(handSocket);
            katanaObject.transform.localPosition = Vector3.zero;
            katanaObject.transform.localRotation = Quaternion.identity;
            katanaObject.SetActive(true);
        }
    }

    void PutKatanaOnBack()
    {
        if (katanaObject != null && backSocket != null)
        {
            katanaObject.transform.SetParent(backSocket);
            katanaObject.transform.localPosition = Vector3.zero;
            katanaObject.transform.localRotation = Quaternion.identity;
            katanaObject.SetActive(true);
        }
    }

    void UpdateHearts()
    {
        if (life == 2 && heart1 != null) heart1.SetActive(false);
        else if (life == 1 && heart2 != null) heart2.SetActive(false);
        else if (life <= 0 && heart3 != null) heart3.SetActive(false);
    }

    void DeactivateHearts()
    {
        if (heart1 != null) heart1.SetActive(false);
        if (heart2 != null) heart2.SetActive(false);
        if (heart3 != null) heart3.SetActive(false);
    }

    void Die()
    {
        isFrozen = true;
        animator.SetBool("IsDead", true);
        gameOverController.ActivarGameOver();
    }

    IEnumerator JumpAfterDelay(float delay)
    {
        jumpRequested = true;
        canJump = false;

        animator.SetBool("Jump", true);
        animator.SetBool("Fall", true);

        yield return new WaitForSeconds(delay);

        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        coyoteTimeCounter = 0f;
        yield return new WaitForSeconds(0.2f);
        gravityMultiplier = 1.5f;
        yield return new WaitForSeconds(0.2f);

        animator.SetBool("Jump", false);

        jumpRequested = false;
        canJump = true;
    }

    IEnumerator RollRoutine(float initialInputMagnitude, Vector3 initialMoveDirection)
    {
        isRolling = true;
        canJump = false;
        isRunning = false;
        isCrouching = true;

        rollDirection = initialInputMagnitude > 0.1f ? initialMoveDirection : transform.forward;

        animator.SetBool("Roll", true);
        animator.SetBool("Croach", true);

        yield return new WaitForSeconds(rollAnimationTriggerDelay);
        yield return new WaitForSeconds(rollDuration - rollAnimationTriggerDelay);

        animator.SetBool("Roll", false);

        isRolling = false;
        canJump = true;
    }

    IEnumerator RollCooldown(float duration)
    {
        canRoll = false;
        yield return new WaitForSeconds(duration);
        canRoll = true;
    }
}
