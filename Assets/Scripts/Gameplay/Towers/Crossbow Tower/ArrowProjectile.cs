using System.Collections;
using UnityEngine;

public class ArrowProjectile : Projectile
{


    [SerializeField] Vector3 RotationOffset;

    public override void Init(Transform SpawnPoint, Enemy target, float damage,TeamTag.Team _team)
    {
        SpawnPoint.transform.LookAt(target.transform);
         transform.SetParent(SpawnPoint);
        transform.localEulerAngles = RotationOffset;
        base.Init(SpawnPoint, target, damage,_team);

      

    }


    public override void LunchToTarget(Enemy target)
    {
       
        Shoot(target);
    }

   


    private void Shoot(Enemy target)
    {
        transform.SetParent(null);

        Vector3 HeadPoint=new Vector3(target.transform.position.x,transform.transform.position.y - (target.agent.height / 2), target.transform.position.z);

        Vector3 direction = HeadPoint - transform.position;
        Rig.AddForce(direction * Speed);
    }



}
