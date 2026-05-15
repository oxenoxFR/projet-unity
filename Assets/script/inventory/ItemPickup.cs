using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData itemData;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Contact avec le joueur ! Tentative de ramassage...");

            // 1. Ajouter à l'inventaire (Icône)
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.Add(itemData);
            }

            // 2. Activer l'arme dans la main
            PlayerShooter shooter = other.GetComponent<PlayerShooter>();
            if (shooter != null)
            {
                shooter.EquipGun();
            }

            // 3. Détruire l'objet au sol
            Destroy(gameObject);
        }
    }
}