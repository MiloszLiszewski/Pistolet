
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Zdrowie gracza")]
    public float maxHealth = 100f;

    [Header("Audio")]
    public AudioSource damageAudio;
    public AudioClip damageSound;
    public AudioClip gameOverSound;

    [Header("Game Over")]

public GameObject gameOverCanvas;
public Behaviour playerMovement;
public Behaviour weaponController;

[Header("Efekt upadku")]
public Transform playerCamera;

public float fallDuration = 1f;
public float fallAngle = 90f;
public float cameraDrop = 0.3f;

private IEnumerator FallAndShowGameOver()
{
    Vector3 targetPosition = Vector3.zero;
    Quaternion targetRotation = Quaternion.identity;

    if (playerCamera != null)
    {
        Vector3 startPosition = playerCamera.localPosition;
        Quaternion startRotation = playerCamera.localRotation;

        targetPosition =
            startPosition + Vector3.down * cameraDrop;

        targetRotation =
            startRotation * Quaternion.Euler(0f, 0f, fallAngle);

        float elapsed = 0f;

        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fallDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            playerCamera.localPosition =
                Vector3.Lerp(startPosition, targetPosition, t);

            playerCamera.localRotation =
                Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        // Ustawienie dokładnej końcowej pozycji.
        playerCamera.localPosition = targetPosition;
        playerCamera.localRotation = targetRotation;
    }

    // Ponowne zabezpieczenie pozycji kamery.
    if (playerCamera != null)
    {
        playerCamera.localPosition = targetPosition;
        playerCamera.localRotation = targetRotation;
    }

    if (gameOverCanvas != null)
        gameOverCanvas.SetActive(true);

    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}

    [Header("Efekt obrażeń")]
    public Image damageOverlay;
    public float maxRedAlpha = 0.45f;
    public float flashIntensity = 0.6f;
    public float flashDuration = 0.25f;

    private float currentHealth;
    public float CurrentHealth => currentHealth;

    private bool isDead = false;
    private float flashTimer = 0f;

    private void Start()
{
    currentHealth = maxHealth;

    UpdateDamageOverlay();

    if (gameOverCanvas != null)
        gameOverCanvas.SetActive(false);

    Debug.Log("Zdrowie gracza: " + currentHealth);
}

    private void Update()
    {
        if (flashTimer > 0f)
            flashTimer -= Time.deltaTime;

        UpdateDamageOverlay();
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0f, currentHealth);

        Debug.Log(
            "Gracz otrzymał " + damage +
            " obrażeń. Pozostałe HP: " + currentHealth
        );

        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        flashTimer = flashDuration;

        if (damageAudio != null && damageSound != null)
            damageAudio.PlayOneShot(damageSound);
    }

    private void UpdateDamageOverlay()
    {
        if (damageOverlay == null)
            return;

        float healthPercent = currentHealth / maxHealth;

        float healthAlpha =
            (1f - healthPercent) * maxRedAlpha;

        float flashAlpha = 0f;

        if (flashTimer > 0f)
        {
            flashAlpha = flashIntensity *
                (flashTimer / flashDuration);
        }

        float finalAlpha = Mathf.Clamp01(
            Mathf.Max(healthAlpha, flashAlpha)
        );

        Color color = Color.red;
        color.a = finalAlpha;

        damageOverlay.color = color;
    }

   private void Die()
{
    isDead = true;

    Debug.Log("Gracz zginął!");

    if (damageAudio != null && gameOverSound != null)
        damageAudio.PlayOneShot(gameOverSound);

    if (playerMovement != null)
        playerMovement.enabled = false;

    if (weaponController != null)
        weaponController.enabled = false;

    

    if (playerCamera != null)
{
    MonoBehaviour[] cameraScripts =
        playerCamera.GetComponents<MonoBehaviour>();

    foreach (MonoBehaviour script in cameraScripts)
    {
        if (script != null &&
            script.GetType().Name == "FirstPersonLook")
        {
            script.enabled = false;
        }
    }
}

if (playerCamera != null)
{
    FirstPersonLook look =
        playerCamera.GetComponent<FirstPersonLook>();

    if (look != null)
        look.enabled = false;
}
    StartCoroutine(FallAndShowGameOver());

    if (playerCamera != null)
{
    Behaviour lookScript =
        playerCamera.GetComponent<Behaviour>();

    if (lookScript != null)
        lookScript.enabled = false;
}
}
public void RestartGame()
{
    SceneManager.LoadScene(
        SceneManager.GetActiveScene().buildIndex
    );
}
}
