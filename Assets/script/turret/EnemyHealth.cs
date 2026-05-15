using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 50;
    private Renderer[] allRenderers;
    private Color[] originalColors;

    void Start()
    {
        allRenderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[allRenderers.Length];

        for (int i = 0; i < allRenderers.Length; i++)
        {
            // On vérifie si le matériau a une couleur avant de la stocker
            if (allRenderers[i].material.HasProperty("_Color"))
            {
                originalColors[i] = allRenderers[i].material.color;
            }
            else if (allRenderers[i].material.HasProperty("_BaseColor"))
            {
                originalColors[i] = allRenderers[i].material.GetColor("_BaseColor");
            }
            else
            {
                originalColors[i] = Color.white; // Valeur par défaut si rien n'est trouvé
            }
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log("Touché ! Vie : " + health);

        StopAllCoroutines();

        foreach (Renderer r in allRenderers)
        {
            // On applique le rouge seulement si le shader le permet
            if (r.material.HasProperty("_Color"))
                r.material.color = Color.red;
            else if (r.material.HasProperty("_BaseColor"))
                r.material.SetColor("_BaseColor", Color.red);
        }

        Invoke("ResetColor", 0.1f);

        if (health <= 0) Die();
    }

    void ResetColor()
    {
        for (int i = 0; i < allRenderers.Length; i++)
        {
            if (allRenderers[i] != null)
            {
                if (allRenderers[i].material.HasProperty("_Color"))
                    allRenderers[i].material.color = originalColors[i];
                else if (allRenderers[i].material.HasProperty("_BaseColor"))
                    allRenderers[i].material.SetColor("_BaseColor", originalColors[i]);
            }
        }
    }

    void Die()
    {
        Debug.Log("Destruction !");
        Destroy(gameObject);
    }
}