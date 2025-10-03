using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
    public string Name;
    public float Speed;
   [HideInInspector] public  float Damage;
    public float LifeTime;
    public Rigidbody Rig;
   [HideInInspector] public TeamTag.Team team;


    public virtual void Init(Transform SpawnPoint,Enemy target,float damage,TeamTag.Team _team)
    {
       team = _team;
        transform.position = SpawnPoint.position;
        Damage = damage;
        Rig.linearVelocity = Vector3.zero;
        gameObject.SetActive(true);
        LunchToTarget(target);
        Invoke("SelfDestroy", LifeTime);

    }


    public virtual void LunchToTarget(Enemy target)
    {

    }


    public virtual void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.TryGetComponent(out IDamagable target)){
            
            if(target.GetTeam() != team) 
            target.TakeDamage(Damage);

           
        }

        SelfDestroy();
    }


    public virtual void SelfDestroy()
    {
        CancelInvoke();
        ObjectPooler.EnqueueObject(this, Name);
    }

}
