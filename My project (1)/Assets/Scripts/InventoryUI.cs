using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;    
    public Transform slotContainer;      
    public GameObject slotPrefab;        
    public Inventory playerInventory;    

    private List<GameObject> slots = new List<GameObject>();

    void Start()
    {
        inventoryPanel.SetActive(false);
    }

    void Update()
    {


    }

    public void ShowInventory()
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        RefreshUI();

    }

    public void RefreshUI()
    {
        foreach (var slot in slots)
        {
            Destroy(slot);
        }
        slots.Clear();

        foreach (var kvp in playerInventory.items)
        {
            ItemData item = kvp.Key;
            int amount = kvp.Value;

            GameObject newSlot = Instantiate(slotPrefab, slotContainer);
            Image img = newSlot.GetComponent<Image>();
            if (img != null)
                img.sprite = item.icon;

            TextMeshProUGUI countText = newSlot.GetComponentInChildren<TextMeshProUGUI>();
            if (countText != null)
                countText.text = amount > 1 ? amount.ToString() : "";

            Button btn = newSlot.GetComponent<Button>();
            Button removeButton = newSlot.transform.Find("RemoveButton")?.GetComponent<Button>();
            GameObject removeButton_object = newSlot.transform.Find("RemoveButton")?.gameObject;

            if (btn != null)
            {
                btn.onClick.AddListener(() => removeButton_object.SetActive(!removeButton_object.activeSelf));
            }

            if (removeButton != null)
            {
                removeButton.onClick.AddListener(() => RemoveItemFromSlot(item));
            }

            slots.Add(newSlot);
        }
    }
    private void RemoveItemFromSlot(ItemData item)
    {
        playerInventory.RemoveItem(item, 1);
        RefreshUI();
    }
}
