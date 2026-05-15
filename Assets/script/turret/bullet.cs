using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 3f;
    public float knockbackForce = 10f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // --- CAS 1 : Ton joueur utilise un CharacterController (Le plus probable) ---
            PlayerKnockback playerKb = other.GetComponent<PlayerKnockback>();
            if (playerKb != null)
            {
                Vector3 direction = (other.transform.position - transform.position).normalized;
                playerKb.AddKnockback(direction, knockbackForce);
            }
            // --- CAS 2 : Ton joueur utilise un Rigidbody classique ---
            else
            {
                Rigidbody rb = other.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    Vector3 direction = (other.transform.position - transform.position).normalized;
                    rb.AddForce(direction * knockbackForce, ForceMode.Impulse);
                }
            }
        }

        // Détruit la balle après avoir touché quelque chose (décor ou joueur)
        Destroy(gameObject);
    }
}