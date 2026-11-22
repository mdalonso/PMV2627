using UnityEngine;

public class OleadaEnemigos : MonoBehaviour
{
    public EnemyData[] enemigosDeLaOleada;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Iniciando oleada de enemigos...");

        for (int i = 0; i < enemigosDeLaOleada.Length; i++)
        {
            EnemyData enemigo = enemigosDeLaOleada[i];
            Debug.Log($"Enemigo {i + 1}: Tipo: {enemigo.type}, Salud: {enemigo.health}, Velocidad: {enemigo.speed}, Color: {enemigo.color}");
        }

    }

    
}
