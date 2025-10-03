using UnityEngine;

[CreateAssetMenu]
public class TowerConfig : ScriptableObject
{
    public string Name;
    public float MaxHP;
    public float Damage;
    public Projectile Bullet;
    public float FireRate;
    public float Range;
    public int MaxLevel;
    public PurchaseData PurchaseData;
    public Sprite Icon;
}
