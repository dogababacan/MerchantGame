using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Portus.Runtime;

namespace Portus.UI
{
    public class GameHUD : MonoBehaviour
    {
        [Header("HUD Elements")]
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text capacityText;
        [SerializeField] private Slider capacitySlider;
        [SerializeField] private TMP_Text inventoryCountText;

        [Header("Formatting")]
        [SerializeField] private string moneyFormat = "Coins: {0}";
        [SerializeField] private string capacityFormat = "Capacity: {0}/{1}";
        [SerializeField] private string inventoryFormat = "Items: {0}";

        private void Start()
        {
            // Initialize display
            UpdateMoneyDisplay(GameState.Instance?.Money ?? 0);
            UpdateCapacityDisplay(0, GameState.Instance?.MaxCapacity ?? 20);
        }

        private void OnEnable()
        {
            if (GameState.Instance != null)
            {
                GameState.Instance.OnMoneyChanged += UpdateMoneyDisplay;
                GameState.Instance.OnCapacityChanged += UpdateCapacityDisplay;
                GameState.Instance.OnInventoryChanged += OnInventoryChanged;
            }
        }

        private void OnDisable()
        {
            if (GameState.Instance != null)
            {
                GameState.Instance.OnMoneyChanged -= UpdateMoneyDisplay;
                GameState.Instance.OnCapacityChanged -= UpdateCapacityDisplay;
                GameState.Instance.OnInventoryChanged -= OnInventoryChanged;
            }
        }

        private void UpdateMoneyDisplay(int money)
        {
            if (moneyText != null)
            {
                moneyText.text = string.Format(moneyFormat, money);

                // Color coding for money
                if (money < 10)
                    moneyText.color = Color.red;
                else if (money < 50)
                    moneyText.color = Color.yellow;
                else
                    moneyText.color = Color.white;
            }
        }

        private void UpdateCapacityDisplay(int used, int max)
        {
            if (capacityText != null)
            {
                capacityText.text = string.Format(capacityFormat, used, max);

                // Color coding for capacity
                float ratio = (float)used / max;
                if (ratio > 0.9f)
                    capacityText.color = Color.red;
                else if (ratio > 0.7f)
                    capacityText.color = Color.yellow;
                else
                    capacityText.color = Color.white;
            }

            if (capacitySlider != null)
            {
                capacitySlider.maxValue = max;
                capacitySlider.value = used;

                // Update slider colors
                var fillImage = capacitySlider.fillRect?.GetComponent<Image>();
                if (fillImage != null)
                {
                    float ratio = (float)used / max;
                    if (ratio > 0.9f)
                        fillImage.color = Color.red;
                    else if (ratio > 0.7f)
                        fillImage.color = Color.yellow;
                    else
                        fillImage.color = Color.green;
                }
            }
        }

        private void OnInventoryChanged(InventorySlot slot)
        {
            UpdateInventoryCount();
        }

        private void UpdateInventoryCount()
        {
            if (inventoryCountText != null && GameState.Instance != null)
            {
                int itemCount = GameState.Instance.GetInventory().Count;
                inventoryCountText.text = string.Format(inventoryFormat, itemCount);
            }
        }

        // Public method to manually refresh all displays
        public void RefreshHUD()
        {
            if (GameState.Instance == null) return;

            UpdateMoneyDisplay(GameState.Instance.Money);
            UpdateCapacityDisplay(GameState.Instance.UsedCapacity, GameState.Instance.MaxCapacity);
            UpdateInventoryCount();
        }
    }
}