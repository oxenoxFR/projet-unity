using UnityEngine;

public class TurretLook : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        // Si le joueur n'existe plus → on essaie de le retrouver
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;

            return; // On ne vise rien tant qu'on n'a pas retrouvé le joueur
        }

        transform.LookAt(player);
    }
}
