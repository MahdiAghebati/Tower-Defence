using System;
using UnityEngine;
using UnityEngine.AI;
using static TeamTag;


[RequireComponent(typeof(CapsuleCollider))]
public abstract class Enemy : MonoBehaviour,IDamagable
{
    public EnemyConfig config;
    public NavMeshAgent agent;
    [SerializeField] EnemyUI ui;
    [SerializeField] Team Team;
    public float HP {  get; private set; }
    CapsuleCollider colider;

    public event Action OnDamageRecieved;
    public  event Action<Enemy> OnDeath;

    CurrencyManager currencyManager;

   

    private void Awake()
    {
        colider = GetComponent<CapsuleCollider>();
        currencyManager = ServiceLocator.Get<CurrencyManager>();
        GameManager.OnGameFinished += OnGameFinished;
    }

    private void OnEnable()
    {
        Init();
    }


    public virtual void Init()
    {
        HP = config.MaxHP;
        agent.speed = config.MoveSpeed;
       colider.enabled = true;
        ui.Init(this);
        GetTarget();
    }

    private void OnGameFinished()
    {
        if(gameObject.activeSelf)
        agent.isStopped = true;
    }



    public virtual void GetTarget()
    {
        agent.SetDestination(PlayerBase.Instance.transform.position);

    }

    public  virtual void TakeDamage(float damage)
    {

       
       if(HP-damage > 0)
        {
            HP -= damage;
        }
        else
        {
            HP = 0;
           
        }
        EventManager.ExecuteEvent(OnDamageRecieved);


        if(HP<=0)
            Death();


    }





    public virtual void Death()
    {
        agent.isStopped=true;
        colider.enabled = false;

        currencyManager.AddCurrency(config.DeathReward);

        EventManager.ExecuteEvent(OnDeath,this);
        Invoke("ReturnToPool", 2);
    }



    private void ReturnToPool()
    {
        ObjectPooler.EnqueueObject(this, config.Name);
    }





    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.TryGetComponent(out IDamagable target))
        {

            if (target.GetTeam() != Team)
            {
                target.TakeDamage(1);
                ReturnToPool();
            }


        }
    }








    public Team GetTeam()
    {
        return Team;
    }




}
