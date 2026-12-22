
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunController : MonoBehaviour
{
    [Header("Efekty")]
    public AudioSource shotAudio;
    public ParticleSystem muzzleFlash;

    [Header("Elementy broni")]
    public GameObject bulletPrefab;
    public Transform muzzle;
    public Camera playerCamera;

    [Header("Ustawienia strzelania")]
    public float bulletSpeed = 30f;
    public float maxDistance = 100f;

    [Header("Tryb 1 - zwykły")]
    public float singleFireCooldown = 0.5f;

    [Header("Tryb 2 - seria")]
    public int burstShotCount = 7;
    public float burstShotInterval = 0.08f;
    public float burstFireCooldown = 0.7f;

    private int currentMode = 1;
    private float nextFireTime = 0f;
    private bool isBurstFiring = false;

    void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                currentMode = 1;

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
                currentMode = 2;
        }

        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.isPressed &&
            Time.time >= nextFireTime &&
            !isBurstFiring)
        {
            if (currentMode == 1)
            {
                Shoot();
                nextFireTime = Time.time + singleFireCooldown;
            }
            else if (currentMode == 2)
            {
                StartCoroutine(FireBurst());
            }
        }
    }

    IEnumerator FireBurst()
    {
        isBurstFiring = true;

        for (int i = 0; i < burstShotCount; i++)
        {
            if (Mouse.current == null ||
                !Mouse.current.leftButton.isPressed)
                break;

            Shoot();

            if (i < burstShotCount - 1)
                yield return new WaitForSeconds(burstShotInterval);
        }

        nextFireTime = Time.time + burstFireCooldown;
        isBurstFiring = false;
    }

    void Shoot()
    {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            targetPoint = hit.point;
        else
            targetPoint = ray.GetPoint(maxDistance);

        Vector3 direction =
            (targetPoint - muzzle.position).normalized;

        if (shotAudio != null)
            shotAudio.Play();

        if (muzzleFlash != null)
            muzzleFlash.Play();

        GameObject bullet = Instantiate(
            bulletPrefab,
            muzzle.position,
            Quaternion.LookRotation(direction)
        );

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(
                direction * bulletSpeed,
                ForceMode.VelocityChange
            );
        }
    }
}
