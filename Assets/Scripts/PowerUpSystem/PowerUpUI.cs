using System;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpUI : MonoBehaviour
{
    public static PowerUpUI Instance { get; private set; }

    [Header("UI Elements")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button card1Button;
    [SerializeField] private Button card2Button;
    [SerializeField] private Button card3Button;
    [SerializeField] private Animator uiAnimator;

    [Header("PowerUp Visuals")]
    [SerializeField] private Sprite[] powerUpSprites;
    [SerializeField] private Image card1Image;
    [SerializeField] private Image card2Image;
    [SerializeField] private Image card3Image;
    [SerializeField] private float closeDelay = 2.0f;

    [Header("Audio")]
    [SerializeField] private AudioClip[] cardFlipSounds;
    [SerializeField] private AudioSource audioSource;

    private Action<int> onSelectionCallback;
    private bool isSelecting = false;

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

        if (panel != null) panel.SetActive(false);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        if (card1Button != null) card1Button.onClick.AddListener(() => SelectCard(0));
        if (card2Button != null) card2Button.onClick.AddListener(() => SelectCard(1));
        if (card3Button != null) card3Button.onClick.AddListener(() => SelectCard(2));
    }

    public void Show(Action<int> callback)
    {
        onSelectionCallback = callback;
        isSelecting = false;

        // Reset images if needed (optional, depends on if you want to show card backs again)
        // ResetCardVisuals(); 

        if (panel != null)
        {
            panel.SetActive(true);
            if (uiAnimator != null)
            {
                uiAnimator.Play("Open");
            }
        }
    }

    public void SelectCard(int index)
    {
        if (isSelecting) return;
        isSelecting = true;

        // Pick a random powerup sprite
        Sprite randomSprite = null;
        if (powerUpSprites != null && powerUpSprites.Length > 0)
        {
            randomSprite = powerUpSprites[UnityEngine.Random.Range(0, powerUpSprites.Length)];
        }

        // Show the sprite on the selected card
        Image targetImage = (index == 0) ? card1Image : (index == 1) ? card2Image : card3Image;
        if (targetImage != null && randomSprite != null)
        {
            targetImage.sprite = randomSprite;
            // Here you could also play a flip animation on the card itself if you had one
        }

        // Play random sound
        if (cardFlipSounds != null && cardFlipSounds.Length > 0 && audioSource != null)
        {
            AudioClip clip = cardFlipSounds[UnityEngine.Random.Range(0, cardFlipSounds.Length)];
            audioSource.PlayOneShot(clip);
        }

        StartCoroutine(CloseSequence(index));
    }

    private System.Collections.IEnumerator CloseSequence(int index)
    {
        yield return new WaitForSeconds(closeDelay);

        if (panel != null)
        {
            panel.SetActive(false);
        }

        onSelectionCallback?.Invoke(index);
    }
}
