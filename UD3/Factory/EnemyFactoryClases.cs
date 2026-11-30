using UnityEngine;

public static class EnemyFactoryClases
{
    public static IEnemy CreateEnemy(string type)
    {
        switch (type)
        {
            case "Goblin":
                return new Goblin();
            case "Orc":
                return new Orc();
            default:
                return null;
        }
    }
}
