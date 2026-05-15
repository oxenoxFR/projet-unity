using UnityEngine;

public class GestionNiveaux : MonoBehaviour
{
    // Glisse ton PlayerArmature ici dans Unity
    public GameObject joueur;

    // Remplace par tes chiffres notés tout à l'heure
    public float destinationX = 100f;
    public float destinationY = 5f;
    public float destinationZ = 100f;

    public void Teleportation()
    {
        // On récupère le composant qui gère les mouvements
        CharacterController cc = joueur.GetComponent<CharacterController>();

        if (cc != null)
        {
            // OBLIGATOIRE : On coupe le contrôleur sinon il bloque la téléportation
            cc.enabled = false;

            // On change la position
            joueur.transform.position = new Vector3(destinationX, destinationY, destinationZ);

            // On le rallume
            cc.enabled = true;

            Debug.Log("Joueur téléporté !");
        }
        else
        {
            Debug.LogError("Erreur : Glisse le Player dans la case Joueur !");
        }
    }
}