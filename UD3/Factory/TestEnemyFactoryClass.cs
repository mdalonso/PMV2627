using UnityEngine;
using UnityEngine.InputSystem;

public class TestEnemyFactoryClass : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            IEnemy enemy = EnemyFactoryClases.CreateEnemy("Goblin");
            enemy.Attack();
        }
        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            IEnemy enemy = EnemyFactoryClases.CreateEnemy("Orc");
            enemy.Attack();
        }

    }
}
