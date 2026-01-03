using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusBar : MonoBehaviour
{
    [Header("Hud items")]

    [SerializeField] Slider hpSlider;
    [SerializeField] TextMeshProUGUI hpText;

    [SerializeField] Slider staminaSlider;
    [SerializeField] TextMeshProUGUI staminaText;

    [SerializeField] GameObject player;
    PlayerStats playerStats;

    void Start()
    {
        if(player == null)
        {
            player = GameObject.FindWithTag("Player");
        }

        playerStats = player.GetComponent<PlayerStats>();
    }
    private void FixedUpdate()
    {
        UpdateStatus();
    }
    public void UpdateStatus()
    {
        hpSlider.maxValue = playerStats.MaxHealthPoints;
        hpText.text = (float)Math.Round(playerStats.HealthPoints, 0) + "/" + (float)Math.Round(playerStats.MaxHealthPoints, 0);
        hpSlider.value = playerStats.HealthPoints;

        staminaSlider.maxValue = playerStats.MaxStaminaPoints;
        staminaText.text = (float)Math.Round(playerStats.StaminaPoints, 0) + "/" + (float)Math.Round(playerStats.MaxStaminaPoints, 0);
        staminaSlider.value = playerStats.StaminaPoints;
    }
}
