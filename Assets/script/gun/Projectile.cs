using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 50f;
    public int damage = 10;

    void Start()
    {
        // On récupère le Rigidbody pour lui donner de la vitesse
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            // On propulse la balle vers l'avant
            rb.linearVelocity = transform.forward * speed;
        }

        // Détruit la balle après 3 secondes pour ne pas ralentir le jeu
        Destroy(gameObject, 3f);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Si on touche un ennemi qui a le script EnemyHealth
        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        // La balle disparaît dès qu'elle touche n'importe quoi
        Destroy(gameObject);
    }
}