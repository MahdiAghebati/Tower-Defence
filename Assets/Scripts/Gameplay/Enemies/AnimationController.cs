using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Enemy BaseEnemy;
    private void Awake()
    {
        BaseEnemy.OnDeath += OnDeath;
    }

    private void OnEnable()
    {
        SetDeathState(false);
    }


    private void OnDeath(Enemy enemy)
    {
        SetDeathState(true);
    }



    private void SetDeathState(bool isdead)
    {
        animator.SetBool("IsDead", isdead);
    }
}
