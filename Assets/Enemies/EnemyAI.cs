
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    [Header("Gracz")]
    public Transform player;

    [Header("Ruch")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 8f;
    public float detectionRange = 15f;

    [Header("Atak wręcz")]
    public float attackRange = 1.8f;
    public float attackDamage = 15f;
    public float attackCooldown = 1.5f;
    public float damageDelay = 0.35f;
    public float attackDuration = 1f;

    [Header("Audio przeciwnika")]
    public AudioSource movementAudio;
    public AudioSource effectsAudio;

    public AudioClip stepsSound;
    public AudioClip chaseSound;
    public AudioClip attackSound;
    public AudioClip hurtSound;
    public AudioClip deathSound;

    [Header("Włóczenie się")]
    public float wanderSpeed = 1f;
    public float wanderRadius = 5f;
    public float idleTimeMin = 3f;
    public float idleTimeMax = 7f;
    public float wanderTimeMin = 2f;
    public float wanderTimeMax = 4f;

    private CharacterController controller;
    private Animator animator;
    private PlayerHealth playerHealth;

    private bool isDead = false;
    private bool isAttacking = false;
    private bool useSecondAttack = false;
    private bool isWandering = false;

    private float wanderTimer;
    private Vector3 wanderCenter;
    private Vector3 wanderTarget;
    private float nextAttackTime = 0f;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();

        wanderCenter = transform.position;
        wanderTimer = Random.Range(idleTimeMin, idleTimeMax);
    }

    private void Update()
    {
        if (isDead || player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;
        bool isChasing = distance <= detectionRange;

        animator.SetBool("IsChasing", isChasing);

        if (!isChasing)
        {
            HandleWandering();
            return;
        }

        isWandering = false;
        animator.SetBool("IsWandering", false);

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (distance <= attackRange)
        {
            controller.SimpleMove(Vector3.zero);
            StopMovementAudio();

            if (!isAttacking && Time.time >= nextAttackTime)
                StartCoroutine(AttackPlayer());

            return;
        }

        if (!isAttacking)
        {
            controller.SimpleMove(
                direction.normalized * moveSpeed
            );

            PlayMovementSound(chaseSound);
        }
        else
        {
            controller.SimpleMove(Vector3.zero);
            StopMovementAudio();
        }
    }

    private IEnumerator AttackPlayer()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        if (effectsAudio != null && attackSound != null)
            effectsAudio.PlayOneShot(attackSound);

        if (animator != null)
        {
            if (useSecondAttack)
                animator.SetTrigger("Attack2");
            else
                animator.SetTrigger("Attack");

            useSecondAttack = !useSecondAttack;
        }

        yield return new WaitForSeconds(damageDelay);

        if (!isDead && player != null)
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0f;

            if (direction.magnitude <= attackRange + 0.3f)
            {
                if (playerHealth == null)
                    playerHealth = player.GetComponent<PlayerHealth>();

                if (playerHealth != null)
                    playerHealth.TakeDamage(attackDamage);
            }
        }

        yield return new WaitForSeconds(
            Mathf.Max(0f, attackDuration - damageDelay)
        );

        isAttacking = false;
    }

    private void HandleWandering()
    {
        wanderTimer -= Time.deltaTime;

        if (!isWandering)
        {
            controller.SimpleMove(Vector3.zero);
            animator.SetBool("IsWandering", false);
            StopMovementAudio();

            if (wanderTimer <= 0f)
            {
                isWandering = true;

                Vector2 randomPoint =
                    Random.insideUnitCircle * wanderRadius;

                wanderTarget = wanderCenter +
                    new Vector3(randomPoint.x, 0f, randomPoint.y);

                wanderTimer = Random.Range(
                    wanderTimeMin,
                    wanderTimeMax
                );
            }

            return;
        }

        Vector3 direction = wanderTarget - transform.position;
        direction.y = 0f;

        if (direction.magnitude < 0.3f || wanderTimer <= 0f)
        {
            isWandering = false;
            wanderTimer = Random.Range(idleTimeMin, idleTimeMax);

            controller.SimpleMove(Vector3.zero);
            animator.SetBool("IsWandering", false);
            StopMovementAudio();
            return;
        }

        animator.SetBool("IsWandering", true);

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        controller.SimpleMove(direction.normalized * wanderSpeed);

        PlayMovementSound(stepsSound);
    }

    private void PlayMovementSound(AudioClip clip)
    {
        if (movementAudio == null || clip == null)
            return;

        movementAudio.loop = true;

        if (movementAudio.clip != clip)
        {
            movementAudio.Stop();
            movementAudio.clip = clip;
            movementAudio.Play();
        }
        else if (!movementAudio.isPlaying)
        {
            movementAudio.Play();
        }
    }

    private void StopMovementAudio()
    {
        if (movementAudio != null && movementAudio.isPlaying)
            movementAudio.Stop();
    }

    public void PlayHurtSound()
    {
        if (!isDead && effectsAudio != null && hurtSound != null)
            effectsAudio.PlayOneShot(hurtSound);
    }

    public void PlayDeathSound()
    {
        StopMovementAudio();

        if (effectsAudio != null && deathSound != null)
            effectsAudio.PlayOneShot(deathSound);
    }

    public void StopAI()
    {
        isDead = true;
        StopAllCoroutines();
        StopMovementAudio();

        if (controller != null)
            controller.enabled = false;
    }
}
