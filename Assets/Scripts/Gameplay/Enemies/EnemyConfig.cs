using UnityEngine;


[CreateAssetMenu]
public class EnemyConfig : ScriptableObject
{
    public string Name;
    public float MaxHP;
    public float Damage;
    public float MoveSpeed;
    public PurchaseData DeathReward;
}
