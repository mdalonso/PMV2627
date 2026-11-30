using UnityEngine;
using UnityEngine.InputSystem;

public class TestEnemyFactory : MonoBehaviour
{
    [SerializeField] EnemyFactoryPref enemyFactory;
    

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            enemyFactory.CreateEnemy("Goblin", new Vector3(2, 2, 0));
        }
        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            enemyFactory.CreateEnemy("Orc", new Vector3(-2, -2, 0));
        }
    }
}
