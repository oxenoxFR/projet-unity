using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 checkpointPosition;
    private CharacterController controller;
    private Rigidbody rb;

    void Start()
    {
        checkpointPosition = transform.position;
        controller = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
    }

    public void SetCheckpoint(Vector3 newCheckpoint)
    {
        checkpointPosition = newCheckpoint;
    }

    public void Respawn()
    {
        // --- SYSTÈME DE VIE (Version mise à jour) ---
        // On utilise FindAnyObjectByType pour supprimer l'avertissement
        UIHearts ui = Object.FindAnyObjectByType<UIHearts>();
        if (ui != null)
        {
            ui.LoseHalfHeart();
        }

        // Désactiver le controller
        if (controller != null)
            controller.enabled = false;

        // Réinitialisation physique (Fix Kinematic précédent)
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Téléportation
        transform.position = checkpointPosition;

        // Réactiver le controller
        if (controller != null)
            controller.enabled = true;
    }
}