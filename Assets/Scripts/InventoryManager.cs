using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class InventoryManager : MonoBehaviour
{
    public List<Cargo> inventory = new List<Cargo>(5);
    public List<Transform> slots = new List<Transform>(5);

    private void Start()
    {
        UpdateVisuals();
    }

    public void UpdateVisuals()
    {
        Debug.Log("refreshing slots");
        foreach (Transform slot in slots)
        {
            foreach (Transform child in slot)
            {
                Destroy(child.gameObject);
            }
        }
        int index = 0;
        foreach (Cargo item in inventory)
        {
            if (item != null)
            {
                GameObject boatThing = Instantiate(item.boatPrefab, slots[index]);
                boatThing.transform.localPosition = Vector3.up * item.boatOffset;
            }
            index++;
        }
    }
    public bool AddCargoToInventory(Cargo cargo)
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i] == null)
            {
                inventory[i] = cargo;
                UpdateVisuals();
                return true;
            }
        }
        return false;
    }
}
