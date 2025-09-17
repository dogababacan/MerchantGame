using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using MedievalMerchant.Inventory;

namespace MedievalMerchant.UI
{
    public class GameHUDToolkit : MonoBehaviour
    {
        [Header("UI Documents")]
        [SerializeField] private UIDocument uiDocument;

        private VisualElement root;
        private Label interactionPrompt;
        private Label notificationMessage;
        private Label playerCoinsHUD;
        private VisualElement notificationPanel;

        private PlayerInventory playerInventory;

        public static GameHUDToolkit Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            if (uiDocument == null)
                uiDocument = GetComponent<UIDocument>();

            root = uiDocument.rootVisualElement;

            // Get UI elements
            interactionPrompt = root.Q<Label>("interaction-prompt");
            notificationMessage = root.Q<Label>("notification-message");
            playerCoinsHUD = root.Q<Label>("player-coins-hud");
            notificationPanel = root.Q<VisualElement>("notification-panel");

            // Hide elements initially
            if (interactionPrompt != null)
                interactionPrompt.style.display = DisplayStyle.None;

            if (notificationPanel != null)
                notificationPanel.style.display = DisplayStyle.None;
        }

        private void Start()
        {
            // Find player inventory
            playerInventory = FindObjectOfType<PlayerInventory>();
            if (playerInventory != null)
            {
                playerInventory.OnCoinsChanged += UpdateCoinsHUD;
                UpdateCoinsHUD(playerInventory.CurrentCoins);
            }
        }

        public void ShowInteractionPrompt(string merchantName)
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.text = $"Press E to trade with {merchantName}";
                interactionPrompt.style.display = DisplayStyle.Flex;
            }
        }

        public void HideInteractionPrompt()
        {
            if (interactionPrompt != null)
                interactionPrompt.style.display = DisplayStyle.None;
        }

        public void ShowNotification(string message, NotificationType type = NotificationType.Info)
        {
            if (notificationMessage == null || notificationPanel == null) return;

            // Set message and styling based on type
            notificationMessage.text = message;

            // Clear previous type classes
            notificationPanel.RemoveFromClassList("notification-success");
            notificationPanel.RemoveFromClassList("notification-error");
            notificationPanel.RemoveFromClassList("notification-info");

            // Add appropriate class
            switch (type)
            {
                case NotificationType.Success:
                    notificationPanel.AddToClassList("notification-success");
                    break;
                case NotificationType.Error:
                    notificationPanel.AddToClassList("notification-error");
                    break;
                case NotificationType.Info:
                default:
                    notificationPanel.AddToClassList("notification-info");
                    break;
            }

            // Show notification
            notificationPanel.style.display = DisplayStyle.Flex;

            // Auto-hide after 3 seconds
            StartCoroutine(HideNotificationAfterDelay(3f));
        }

        private IEnumerator HideNotificationAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);

            if (notificationPanel != null)
                notificationPanel.style.display = DisplayStyle.None;
        }

        private void UpdateCoinsHUD(int coins)
        {
            if (playerCoinsHUD != null)
                playerCoinsHUD.text = $"Coins: {coins}";
        }

        public void ShowTradingFeedback(string itemName, int price, bool wasBuying, bool success)
        {
            if (!success)
            {
                string errorMessage = wasBuying ?
                    $"Cannot buy {itemName} - Not enough coins!" :
                    $"Cannot sell {itemName}";
                ShowNotification(errorMessage, NotificationType.Error);
            }
            else
            {
                string action = wasBuying ? "Bought" : "Sold";
                string successMessage = $"{action} {itemName} for {price} coins";
                ShowNotification(successMessage, NotificationType.Success);
            }
        }
    }

    public enum NotificationType
    {
        Info,
        Success,
        Error
    }
}