using UnityEngine;

public class PlayerKnockback : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 impact = Vector3.zero;
    public float mass = 3f; // Plus la masse est grande, moins tu seras repoussé

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (controller == null) return;

        // Si un impact a été reçu, on l'applique chaque frame pour créer un glissement fluide
        if (impact.magnitude > 0.2f)
        {
            controller.Move(impact * Time.deltaTime);
        }

        // On dissipe la force petit à petit avec le temps (effet de friction)
        impact = Vector3.Lerp(impact, Vector3.zero, 5f * Time.deltaTime);
    }

    // Cette fonction est appelée par la balle pour pousser le joueur
    public void AddKnockback(Vector3 direction, float force)
    {
        direction.Normalize();

        // --- LA CORRECTION EST ICI ---
        // On force l'axe Y (hauteur) à une valeur minuscule (0.1f) 
        // pour que tu recules horizontalement au lieu de t'envoler !
        direction.y = 0.1f;

        impact += direction * force / mass;
    }
}