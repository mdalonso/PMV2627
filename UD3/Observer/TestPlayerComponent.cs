using UnityEngine;
using UnityEngine.InputSystem;

public class TestPlayerComponent : MonoBehaviour
{
    private HealthComponent healthComponent;

    void Awake()
    {
        healthComponent = GetComponent<HealthComponent>();
    }
    

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            healthComponent.TakeDamage(2);
        }
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            healthComponent.TakeDamage(100);
        }
    }
}
