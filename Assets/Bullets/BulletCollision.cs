
using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    public GameObject impactPrefab;
    [HideInInspector]
public float damage = 20f;
    private bool hasHit = false;

    private void OnCollisionEnter(Collision collision)
    { Debug.Log("POCISK OnCollisionEnter: " + collision.gameObject.name);
        if (hasHit)
            return;

        ContactPoint contact = collision.contacts[0];

        HandleHit(
            collision.transform,
            contact.point,
            contact.normal
        );
    }

    
private void OnTriggerEnter(Collider other)
{
    if (hasHit || !other.CompareTag("EnemyHitbox"))
        return;

    hasHit = true;

    EnemyHealth enemyHealth =
        other.GetComponentInParent<EnemyHealth>();

    if (enemyHealth != null)
    {
        enemyHealth.TakeDamage(damage);
    }
    else
    {
        Debug.LogWarning("Nie znaleziono EnemyHealth na przeciwniku!");
    }

    Rigidbody rb = GetComponent<Rigidbody>();

    if (rb != null)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    Collider col = GetComponent<Collider>();

    if (col != null)
        col.enabled = false;

    Renderer[] renderers = GetComponentsInChildren<Renderer>();

    foreach (Renderer renderer in renderers)
    {
        renderer.enabled = false;
    }
}


    private void HandleHit(
        Transform hitTransform,
        Vector3 hitPoint,
        Vector3 hitNormal)
    {
        if (hasHit)
            return;

        hasHit = true;

        if (impactPrefab != null)
        {
            GameObject impact = Instantiate(
                impactPrefab,
                hitPoint + hitNormal * 0.01f,
                Quaternion.LookRotation(-hitNormal)
            );

            impact.transform.SetParent(hitTransform, true);

            Debug.Log("Utworzono BulletImpact: " + impact.name);
        }
        else
        {
            Debug.LogError("Nie przypisano Impact Prefab!");
        }

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Collider col = GetComponent<Collider>();

        if (col != null)
            col.enabled = false;

        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = false;
        }
    }
}
