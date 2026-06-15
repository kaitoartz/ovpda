using UnityEngine;
using FS_CombatSystem;

public class PowerUpInteractable : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private KeyCode interactionKey = KeyCode.E;
    [SerializeField] private string prayAnimationStateName = "Pray";
    [SerializeField] private GameObject visualEffects;
    [SerializeField] private GameObject interactUI;

    private bool canInteract = false;
    private MeleeFighter playerFighter;

    private void Start()
    {
        if (visualEffects != null)
        {
            visualEffects.SetActive(true);
        }
    }

    private void Update()
    {
        if (canInteract && Input.GetKeyDown(interactionKey))
        {
            Interact();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerFighter = other.GetComponent<MeleeFighter>();
            if (playerFighter != null && !playerFighter.IsDead)
            {
                canInteract = true;
                if (interactUI != null)
                {
                    interactUI.SetActive(true);
                }
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
            playerFighter = null;
            if (interactUI != null) interactUI.SetActive(false);
        }
    }

    private void Interact()
    {
        if (playerFighter == null) return;

        // Disable movement
        playerFighter.StopMovement = true;

        // Disable Combat Input
        var inputManager = playerFighter.GetComponent<CombatInputManager>();
        if (inputManager != null) inputManager.enabled = false;

        // Disable Camera Orbit
        var combatController = playerFighter.GetComponent<FS_CombatSystem.CombatController>();
        if (combatController != null && combatController.CameraOrbit != null)
        {
            combatController.CameraOrbit.enabled = false;
        }

        // Show Cursor
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        //disable interact UI
        if (interactUI != null) interactUI.SetActive(false);

        // Subscribe to Animation Event Bridge
        var bridge = playerFighter.GetComponent<PlayerPowerUpBridge>();
        if (bridge != null)
        {
            bridge.OnPrayEventTriggered += ShowPowerUpUI;
        }
        else
        {
            Debug.LogWarning("PlayerPowerUpBridge not found on Player! UI will not show via Animation Event.");
            // Fallback: Show immediately if bridge is missing? Or just log warning.
            // ShowPowerUpUI(); 
        }

        // Play Pray Animation
        Animator playerAnimator = playerFighter.GetComponent<Animator>();
        if (playerAnimator != null)
        {
            playerAnimator.Play(prayAnimationStateName);
        }

        // UI is now triggered by Animation Event calling ShowPowerUpUI()
    }

    // Call this from Animation Event in the "Pray" animation
    public void ShowPowerUpUI()
    {
        // Unsubscribe to avoid double calls
        if (playerFighter != null)
        {
            var bridge = playerFighter.GetComponent<PlayerPowerUpBridge>();
            if (bridge != null)
            {
                bridge.OnPrayEventTriggered -= ShowPowerUpUI;
            }
        }

        if (PowerUpUI.Instance != null)
        {
            PowerUpUI.Instance.Show(OnPowerUpSelected);
        }
        else
        {
            Debug.LogError("PowerUpUI Instance not found!");
            OnPowerUpSelected(-1);
        }
    }

    private void OnPowerUpSelected(int selectionIndex)
    {
        Debug.Log($"PowerUp Selected: {selectionIndex}");

        if (selectionIndex >= 0)
        {
            ApplyPowerUp(selectionIndex);
        }

        // Hide Cursor
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Play Get Up Animation
        if (playerFighter != null)
        {
            Animator playerAnimator = playerFighter.GetComponent<Animator>();
            if (playerAnimator != null)
            {
                playerAnimator.Play("PrayingUp");
            }
        }

        StartCoroutine(RestoreControlsRoutine());
    }

    private System.Collections.IEnumerator RestoreControlsRoutine()
    {
        // Wait for the get up animation to finish (adjust time as needed)
        yield return new WaitForSeconds(2.0f);

        // Restore movement and input
        if (playerFighter != null)
        {
            playerFighter.StopMovement = false;

            var inputManager = playerFighter.GetComponent<CombatInputManager>();
            if (inputManager != null) inputManager.enabled = true;

            var combatController = playerFighter.GetComponent<FS_CombatSystem.CombatController>();
            if (combatController != null && combatController.CameraOrbit != null)
            {
                combatController.CameraOrbit.enabled = true;
            }
        }

        // Destroy this object or disable it
        Destroy(gameObject);
    }

    private void ApplyPowerUp(int index)
    {
        // Implement your powerup logic here
        if (index == 0)
        {
            // Example: playerFighter.Heal(100);
        }
        else
        {
            // Example: playerFighter.IncreaseDamage(10);
        }
    }
}
