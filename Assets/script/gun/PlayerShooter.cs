using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [Header("Référence de l'arme dans la main")]
    public Gun gunInHand;

    public void EquipGun()
    {
        if (gunInHand != null)
        {
            gunInHand.gameObject.SetActive(true);
            Debug.Log("L'objet dans la main est maintenant ACTIF !");
        }
        else
        {
            Debug.LogError("Erreur : Aucune arme n'est glissée dans la case Gun In Hand du joueur !");
        }
    }

    public void OnFire(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Clic de souris détecté !");

            if (gunInHand != null && gunInHand.gameObject.activeSelf)
            {
                gunInHand.Shoot();
            }
            else if (gunInHand == null)
            {
                Debug.LogWarning("Le joueur essaie de tirer mais Gun In Hand est VIDE dans l'inspecteur.");
            }
            else
            {
                Debug.Log("Le joueur clique mais l'arme est désactivée (pas encore ramassée).");
            }
        }
    }
}