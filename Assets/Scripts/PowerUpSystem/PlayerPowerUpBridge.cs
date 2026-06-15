using System;
using UnityEngine;

public class PlayerPowerUpBridge : MonoBehaviour
{
    public event Action OnPrayEventTriggered;

    // This method is called by the Animation Event on the Player's Animator
    public void TriggerPowerUpUI()
    {
        OnPrayEventTriggered?.Invoke();
    }
}
