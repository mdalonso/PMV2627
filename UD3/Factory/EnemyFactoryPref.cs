using UnityEditor;
using UnityEngine;

public class EnemyFactoryPref : MonoBehaviour
{
    public GameObject goblinPrefab;
    public GameObject orcPrefab;


    public GameObject CreateEnemy(string type,Vector3 position)
    {
        switch (type)
        {
            case "Goblin":
                return Instantiate(goblinPrefab, position, Quaternion.identity);
            case "Orc":
                return Instantiate(orcPrefab, position, Quaternion.identity);
            default:
                return null;
        }
    }
   
}
