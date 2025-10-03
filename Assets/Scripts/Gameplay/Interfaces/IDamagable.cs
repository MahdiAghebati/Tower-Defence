using UnityEngine;

public interface IDamagable 
{

    public void TakeDamage(float damage);

    public TeamTag.Team GetTeam();
}
