using UnityEngine;

public class HealthAudio : MonoBehaviour
{
    [SerializeField] HealthComponent playerHealth;

    public void OnEnable()
    {
        playerHealth.OnDeath += PlayDeathSound;
    }
    public void OnDisable()
    {
        playerHealth.OnDeath -= PlayDeathSound;
    }

    void PlayDeathSound()
    {
        //Lógica de reproducción de sonido
        Debug.Log("SONIDO DE MUERTE");
    }
    
}
