using UnityEngine;
using TMPro; // Pour gérer le texte

public class FinishLine : MonoBehaviour
{
    public GameObject victoryUI;   // Glisse ton texte ici dans l'Inspecteur
    public GameObject retryButton; // Glisse ton bouton ici dans l'Inspecteur

    private void OnTriggerEnter(Collider other)
    {
        // On vérifie si c'est bien le joueur (Tag "Player")
        if (other.CompareTag("Player"))
        {
            // 1. On affiche l'interface de victoire
            if (victoryUI != null) victoryUI.SetActive(true);
            if (retryButton != null) retryButton.SetActive(true);

            // 2. LIBÉRATION DE LA SOURIS
            // On débloque la souris pour pouvoir cliquer sur le bouton
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // 3. OPTIONNEL : FIGER LE JEU
            // Si tu veux que le perso s'arrête de bouger, retire les // ci-dessous :
            // Time.timeScale = 0f; 

            Debug.Log("Niveau terminé ! La souris est libre.");
        }
    }
}