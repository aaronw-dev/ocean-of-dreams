using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    public InventoryManager playerInventory;
    public Sprite transparentSprite; // Sprite to show when slot is empty

    [Header("UI Slots")]
    public Image[] slotImages;
    private const int MAX_SLOTS = 5;

    void Start()
    {
        UpdateInventoryUI();
    }
    public void UpdateInventoryUI()
    {
        if (playerInventory == null || slotImages == null) return;

        for (int i = 0; i < MAX_SLOTS; i++)
        {
            if (slotImages[i] == null) continue;

            // Check if there's a cargo item in this slot
            if (i < playerInventory.inventory.Count && playerInventory.inventory[i] != null)
            {
                // Set the sprite from the cargo item
                slotImages[i].sprite = playerInventory.inventory[i].sprite;
                slotImages[i].color = Color.white; // Make sure it's visible
            }
            else
            {
                // Set transparent sprite for empty slot
                slotImages[i].sprite = transparentSprite;
                slotImages[i].color = Color.white;
            }
        }
    }

    public void OnInventoryChanged()
    {
        UpdateInventoryUI();
    }
}