using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SlotBehavior : MonoBehaviour
{
    public Image icon;                    
    public TextMeshProUGUI countText;     
    public Button deleteButton;          

    private Inventory inventory;
    private ItemData currentItem;

    private void Awake()
    {

        if (icon == null)
            icon = GetComponent<Image>();

        if (countText == null)
            countText = GetComponentInChildren<TextMeshProUGUI>();


        if (deleteButton == null)
            deleteButton = GetComponentInChildren<Button>();

        if (deleteButton != null)
        {
            deleteButton.gameObject.SetActive(false);
            deleteButton.onClick.AddListener(OnDeleteButton);
        }
    }

    public void Initialize(ItemData item, int amount, Inventory inv)
    {
        currentItem = item;
        inventory = inv;

        if (icon != null) icon.sprite = item.icon;
        if (countText != null) countText.text = amount > 1 ? amount.ToString() : "";
    }

    public void OnSlotClick()
    {
        if (deleteButton != null)
            deleteButton.gameObject.SetActive(!deleteButton.gameObject.activeSelf);
    }

    private void OnDeleteButton()
    {
        if (inventory != null && currentItem != null)
        {

            inventory.RemoveItem(currentItem, inventory.GetItemAmount(currentItem));

            if (deleteButton != null)
                deleteButton.gameObject.SetActive(false);

            InventoryUI ui = inventory.GetComponent<InventoryUI>();
            if (ui != null)
                ui.RefreshUI();
        }
    }
}
