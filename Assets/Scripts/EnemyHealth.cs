
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Zdrowie przeciwnika")]
    public float maxHealth = 200f;

    [Header("Wizualne uszkodzenia")]
    public Color damagedColor = new Color(0.45f, 0.12f, 0.12f);
    public Color criticalColor = new Color(0.2f, 0.03f, 0.03f);

    private float currentHealth;
    private Animator animator;
    private EnemyAI enemyAI;
    private bool isDead = false;

    private Renderer[] enemyRenderers;
    private MaterialPropertyBlock propertyBlock;

    private void Start()
    {
        currentHealth = maxHealth;

        animator = GetComponent<Animator>();
        enemyAI = GetComponent<EnemyAI>();

        enemyRenderers = GetComponentsInChildren<Renderer>();
        propertyBlock = new MaterialPropertyBlock();

        UpdateAppearance();
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0f, currentHealth);

        Debug.Log(
            "Przeciwnik otrzymał " + damage +
            " obrażeń. Pozostałe HP: " + currentHealth
        );

        UpdateAppearance();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }
        if (enemyAI != null) enemyAI.PlayHurtSound();
        if (animator != null)
            animator.SetTrigger("TakeDamage");
    }

    private void UpdateAppearance()
    {
        float healthPercent = currentHealth / maxHealth;

        Color targetColor = Color.white;

        if (healthPercent <= 0.25f)
        {
            targetColor = criticalColor;
        }
        else if (healthPercent <= 0.5f)
        {
            targetColor = damagedColor;
        }
        else if (healthPercent <= 0.75f)
        {
            targetColor = Color.Lerp(
                Color.white,
                damagedColor,
                0.4f
            );
        }

        foreach (Renderer rend in enemyRenderers)
        {
            rend.GetPropertyBlock(propertyBlock);

            propertyBlock.SetColor(
                "_BaseColor",
                targetColor
            );

            rend.SetPropertyBlock(propertyBlock);
        }
    }

    private void Die()
    {
        isDead = true;

        if (enemyAI != null)
{
    enemyAI.PlayDeathSound();
    enemyAI.StopAI();
}

        if (animator != null)
            animator.SetTrigger("Die");

        Debug.Log("Przeciwnik został pokonany.");
    }
}
