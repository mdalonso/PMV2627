using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
public class EnemyManager : MonoBehaviour
{

    private List<GameObject> enemigos= new List<GameObject>();
    private int _maxEnemies = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AgregarEnemigo("Orco");

        AgregarEnemigo("Duende");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AgregarEnemigo(string enemyName)
    {
        if (enemigos.Count < _maxEnemies)
        {
            GameObject e=new GameObject(enemyName);
            
            if (!enemigos.Contains(e))
            {
                enemigos.Add(e);
                Debug.Log($"Enemigo {enemyName} agregado. Total de enemigos: {enemigos.Count}");
            }
            else
            {
                Debug.Log($"El enemigo {enemyName} ya existe en la lista.");
            }
        }
    }
}
