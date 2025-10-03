
using UnityEngine;

public class CannonBall : Projectile
{
    [SerializeField] float Height;
    [SerializeField] float DamageRaduis;

   

    public override void LunchToTarget(Enemy target)
    {
        Vector3 launchVelocity = GetLaunchVelocity(transform.position, target.transform.position, Height);
        Rig.linearVelocity = launchVelocity;

       
    }

   






    private Vector3 GetLaunchVelocity(Vector3 start, Vector3 end, float height)
    {
        float gravity = Physics.gravity.y;

        Vector3 horizontalDir = new Vector3(end.x - start.x, 0, end.z - start.z);
        float horizontalDist = horizontalDir.magnitude;

        float time = CalculateFlightTime(start.y, end.y, height, gravity);

        Vector3 horizontalVel = horizontalDir.normalized * (horizontalDist / time);
        float verticalVel = (end.y - start.y) / time - (0.5f * gravity * time) + height;

        return horizontalVel + Vector3.up * verticalVel;
    }

    private float CalculateFlightTime(float startY, float endY, float maxHeight, float gravity)
    {

        float timeUp = Mathf.Sqrt(-2 * (maxHeight - startY) / gravity);

        float timeDown = Mathf.Sqrt(-2 * (maxHeight - endY) / gravity);

        return timeUp + timeDown;
    }


    public override void OnCollisionEnter(Collision collision)
    {


     Collider[] colliders=   Physics.OverlapSphere(transform.position, DamageRaduis);
        for (int i = 0; i < colliders.Length; i++) {

            if (colliders[i].transform.TryGetComponent(out IDamagable target))
            {
               
                if (target.GetTeam() != team)
                    target.TakeDamage(Damage);


            }

        }

        SelfDestroy();
     
    }
}