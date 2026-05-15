using UnityEngine;
using UnityEngine.InputSystem; // Obligatoire pour détecter le clic

public class Gun : MonoBehaviour
{
    [Header("Paramètres du Projectile")]
    public GameObject projectilePrefab;
    public Transform shootPoint;

    void Update()
    {
        // --- C'EST CETTE PARTIE QUI MANQUAIT ---
        // On vérifie si le bouton gauche de la souris est pressé ce cadre
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (projectilePrefab == null || shootPoint == null) return;

        // 1. On crée un rayon qui part du centre de l'écran (la caméra)
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Vector3 targetPoint;

        // 2. On regarde si on touche quelque chose, sinon on vise au loin (100m)
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(100);
        }

        // 3. On calcule la direction entre ton pistolet et le point visé
        Vector3 direction = (targetPoint - shootPoint.position).normalized;

        Debug.Log("PAN ! Tir vers la cible !");

        // 4. On crée la balle
        Instantiate(projectilePrefab, shootPoint.position, Quaternion.LookRotation(direction));
    }
}