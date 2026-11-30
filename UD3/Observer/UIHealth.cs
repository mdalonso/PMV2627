using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIHealth : MonoBehaviour
{
    [SerializeField] private HealthComponent playerHealth;
    [SerializeField] private TextMeshProUGUI displayText;

    void OnEnable()
    {
        //suscripción a los eventos
        playerHealth.OnHealthChanged += UpdateUI;
    }
    void OnDisable()
    {
        playerHealth.OnHealthChanged -= UpdateUI;

    }
    void UpdateUI(int health)
    {
        displayText.text = $"Vida actual: {health}";
    }
}
