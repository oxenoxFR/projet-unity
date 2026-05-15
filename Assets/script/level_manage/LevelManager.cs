using UnityEngine;
using UnityEngine.SceneManagement; // Obligatoire pour changer de scène

public class LevelManager : MonoBehaviour
{
    public void RestartLevel()
    {
        // Recharge la scène qui est actuellement ouverte
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // Remet le temps à la normale (au cas où tu l'avais figé)
        Time.timeScale = 1;
    }
}