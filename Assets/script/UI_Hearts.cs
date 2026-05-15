using UnityEngine;
using UnityEngine.UIElements;

public class UIHearts : MonoBehaviour
{
    public Texture2D fullHeart;
    public Texture2D halfHeart;
    public Texture2D emptyHeart;

    private VisualElement container;

    private int maxHearts = 3;
    private int currentHalfHearts;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        container = root.Q<VisualElement>("heartsContainer");

        currentHalfHearts = maxHearts * 2;

        UpdateHearts();
    }

    // --- CETTE FONCTION MANQUAIT ---
    public void LoseHalfHeart()
    {
        currentHalfHearts--;

        if (currentHalfHearts < 0)
        {
            Debug.Log("Game Over");
            currentHalfHearts = 0;
        }

        UpdateHearts(); // On rafraîchit l'affichage
    }
    // -------------------------------

    void UpdateHearts()
    {
        // Sécurité : si le container n'est pas trouvé
        if (container == null) return;

        container.Clear();

        for (int i = 0; i < maxHearts; i++)
        {
            VisualElement heart = new VisualElement();
            heart.style.width = 40; // Un peu plus grand pour mieux voir
            heart.style.height = 40;
            heart.style.marginRight = 5;

            int value = currentHalfHearts - (i * 2);

            if (value >= 2)
                heart.style.backgroundImage = new StyleBackground(fullHeart);
            else if (value == 1)
                heart.style.backgroundImage = new StyleBackground(halfHeart);
            else
                heart.style.backgroundImage = new StyleBackground(emptyHeart);

            container.Add(heart);
        }
    }
}