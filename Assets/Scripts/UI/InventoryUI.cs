using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MedievalMerchant.Inventory;
using System.Collections.Generic;

namespace MedievalMerchant.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private Transform itemContainer;
        [SerializeField] private GameObject itemSlotPrefab;
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI weightText;

        private PlayerInventory playerInventory;
        private List<InventorySlotUI> itemSlots = new List<InventorySlotUI>();

        private void Awake()
        {
            playerInventory = FindFirstObjectByType<PlayerInventory>();
        }

        private void OnEnable()
        {
            if (playerInventory != null)
            {
                playerInventory.OnItemAdded += RefreshInventory;
                playerInventory.OnItemRemoved += RefreshInventory;
                playerInventory.OnCoinsChanged += UpdateCoinsDisplay;
            }
        }

        private void OnDisable()
        {
            if (playerInventory != null)
            {
                playerInventory.OnItemAdded -= RefreshInventory;
                playerInventory.OnItemRemoved -= RefreshInventory;
                playerInventory.OnCoinsChanged -= UpdateCoinsDisplay;
            }
        }

        private void Start()
        {
            InitializeInventorySlots();
            RefreshInventory(null);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.I))
            {
                ToggleInventory();
            }
        }

        private void InitializeInventorySlots()
        {
            if (itemSlotPrefab == null || itemContainer == null) return;

            // Create enough slots for max inventory
            for (int i = 0; i < 20; i++) // Default max slots
            {
                GameObject slot = Instantiate(itemSlotPrefab, itemContainer);
                var slotUI = slot.GetComponent<InventorySlotUI>();
                if (slotUI != null)
                {
                    itemSlots.Add(slotUI);
                }
            }
        }

        private void RefreshInventory(InventoryItem changedItem)
        {
            if (playerInventory == null) return;

            var items = playerInventory.GetItems();

            // Clear all slots first
            foreach (var slot in itemSlots)
            {
                slot.ClearSlot();
            }

            // Fill slots with current items
            for (int i = 0; i < items.Count && i < itemSlots.Count; i++)
            {
                itemSlots[i].SetItem(items[i]);
            }

            UpdateWeightDisplay();
        }

        private void UpdateCoinsDisplay(int coins)
        {
            if (coinsText != null)
            {
                coinsText.text = $"Coins: {coins}";
            }
        }

        private void UpdateWeightDisplay()
        {
            if (weightText != null && playerInventory != null)
            {
                weightText.text = $"Weight: {playerInventory.CurrentWeight}/100";
            }
        }

        public void ToggleInventory()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(!inventoryPanel.activeSelf);
            }
        }
    }
}