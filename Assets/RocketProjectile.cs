using UnityEngine;

public class RocketProjectile : MonoBehaviour
{
    [SerializeField] float explosionRadius = 4f;
    [SerializeField] LayerMask hitLayers;
    [SerializeField] GameObject explosionEffect;

    float damageAmount;
    float speed;
    float knockback;
    float lifetime;

    Rigidbody rb;

    public void Initialize(float damage, float velocity, float life, float force)
    {
        damageAmount = damage;
        speed = velocity;
        lifetime = life;
        knockback = force;

        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speed;
        }

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Explode();
    }

    void Explode()
    {
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, hitLayers);

        foreach (Collider hit in hits)
        {
            Damageable damageable = hit.GetComponent<Damageable>();
            if (damageable != null)
            {
                Vector3 direction = (hit.transform.position - transform.position).normalized;
                damageable.Hit(direction * knockback, damageAmount);
            }
        }

        Destroy(gameObject);
    }
}
