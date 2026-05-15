using UnityEngine;

public class TurretShoot : MonoBehaviour
{
    [Header("Références")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Transform player;

    [Header("Réglages")]
    public float fireRate = 1f;
    public float range = 20f;

    private float fireTimer = 0f;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // Calcul de la distance
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= range)
        {
            // La tourelle pivote pour te faire face
            transform.LookAt(player);

            fireTimer += Time.deltaTime;
            if (fireTimer >= fireRate)
            {
                Shoot();
                fireTimer = 0f;
            }
        }
    }

    void Shoot()
    {
        // --- TEXTES DE SÉCURITÉ DANS LA CONSOLE ---
        Debug.Log("La tourelle TENTE de tirer !");

        if (bulletPrefab == null)
        {
            Debug.LogError("ERREUR : Il manque le Bullet Prefab dans l'Inspecteur de la tourelle !");
            return;
        }

        if (firePoint == null)
        {
            Debug.LogError("ERREUR : Il manque le Fire Point dans l'Inspecteur de la tourelle !");
            return;
        }
        // ------------------------------------------

        // Si tout est OK, on crée la balle
        Debug.Log("Balle créée avec succès !");
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}