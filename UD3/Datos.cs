using UnityEngine;

public enum EnemyType
{
    Slime,
    Skeleton,
    Bat,
    Orc
}

[System.Serializable]
public struct EnemyData
{
    public EnemyType type;
    public int health;
    public float speed;
    public Color color;

    public EnemyData(EnemyType type, int health, float speed, Color color)
    {
        this.type = type;
        this.health = health;
        this.speed = speed;
        this.color = color;
    }
}