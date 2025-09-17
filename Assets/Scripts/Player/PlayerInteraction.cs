using UnityEngine;
using UnityEngine.InputSystem;
using MedievalMerchant.Trading;
using MedievalMerchant.UI;

namespace MedievalMerchant.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Interaction")]

        private Merchant currentMerchant;
        private PlayerInput playerInput;
        private InputAction interactAction;

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
        }

        private void OnEnable()
        {
            if (playerInput != null)
            {
                interactAction = playerInput.actions["Interact"];
                if (interactAction != null)
                {
                    interactAction.performed += OnInteractPerformed;
                    Debug.Log("Interact action found and subscribed");
                }
                else
                {
                    Debug.LogError("Interact action not found in input actions!");
                }
            }
            else
            {
                Debug.LogError("PlayerInput component not found!");
            }
        }

        private void OnDisable()
        {
            if (interactAction != null)
                interactAction.performed -= OnInteractPerformed;
        }

        public void OnInteractPerformed(InputAction.CallbackContext context)
        {
            Debug.Log($"E key pressed! Phase: {context.phase}"); // Debug to see if input is detected
            if (currentMerchant != null)
            {
                Debug.Log("Merchant found, calling InteractWithMerchant");
                InteractWithMerchant();
            }
            else
            {
                Debug.Log("No merchant nearby");
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            var merchant = other.GetComponent<Merchant>();
            if (merchant != null && merchant.IsInteractable)
            {
                currentMerchant = merchant;

                // Show UI prompt instead of debug message
                if (GameHUDToolkit.Instance != null)
                {
                    GameHUDToolkit.Instance.ShowInteractionPrompt(merchant.Data.merchantName);
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            var merchant = other.GetComponent<Merchant>();
            if (merchant == currentMerchant)
            {
                currentMerchant = null;

                // Hide UI prompt
                if (GameHUDToolkit.Instance != null)
                {
                    GameHUDToolkit.Instance.HideInteractionPrompt();
                }
            }
        }

        private void InteractWithMerchant()
        {
            if (currentMerchant == null) return;

            Debug.Log($"Opening trading UI with {currentMerchant.Data.merchantName}!");

            // Open trading UI (UI Toolkit version)
            if (TradingUIToolkit.Instance != null)
            {
                TradingUIToolkit.Instance.OpenTradingUI(currentMerchant);
            }
            else
            {
                Debug.LogError("TradingUIToolkit not found! Make sure TradingUIToolkit is in the scene.");
            }
        }
    }
}