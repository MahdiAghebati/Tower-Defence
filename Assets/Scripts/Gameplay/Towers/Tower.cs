
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public abstract class Tower : MonoBehaviour
{

    public TowerConfig config;
    [SerializeField] Transform SpawnPoint;
    [SerializeField] TeamTag.Team Team;
    public int Level {  get; private set; }
    public List<Enemy> InRangeEnemies {  get; private set; } = new List<Enemy>();

    public event Action OnEnemyEntered;
    public event Action OnEnemyRemoved;

    Coroutine ShootCoroutine;

    public virtual void Awake()
    {
        Init();
    }

    public virtual void Init()
    {
        ObjectPooler.SetupPool(config.Bullet, 1, config.Bullet.Name);
        GameManager.OnGameFinished += OnGameFinished;
        OnEnemyEntered += StartShooting;
      SphereCollider collider=  GetComponent<SphereCollider>();
        collider.radius = config.Range;
        collider.isTrigger = true;

       

    }



    private void OnGameFinished()
    {
        StopShooting();
    }


    public virtual void AddEnemy(Enemy enemy)
    {
        InRangeEnemies.Add(enemy);
        enemy.OnDeath += RemoveEnemy;


        EventManager.ExecuteEvent(OnEnemyEntered);
    }

    public virtual void RemoveEnemy(Enemy enemy)
    {
        InRangeEnemies.Remove(enemy);
        enemy.OnDeath -= RemoveEnemy;

        EventManager.ExecuteEvent(OnEnemyRemoved);
    }


    public virtual void OnTriggerEnter(Collider other)
    {

        if (other.transform.TryGetComponent(out Enemy target))
        {

            AddEnemy(target);
        }
    }

    public virtual void OnTriggerExit(Collider other)
    {

        if (other.transform.TryGetComponent(out Enemy target))
        {

            RemoveEnemy(target);
        }
    }





    public virtual void StartShooting()
    {

        if (ShootCoroutine == null)
        {
         ShootCoroutine=  StartCoroutine(ShootAtTarget());
        }
    }


    private void StopShooting()
    {
        OnEnemyEntered += StartShooting;
        StopAllCoroutines();
    }

    public virtual IEnumerator ShootAtTarget()
    {
        while (InRangeEnemies.Count > 0)
        {
            Enemy target = GetClosestTarget();
            SpawnPoint.transform.LookAt(target.transform.position);
            Projectile projectile = ObjectPooler.DequeueObject<Projectile>(config.Bullet.Name);
            projectile.Init(SpawnPoint, target, config.Damage,Team);

            yield return new WaitForSeconds(config.FireRate);
        }
        ShootCoroutine = null;
    }



    public Enemy GetClosestTarget()
    {

        return InRangeEnemies[0];
    }


    public virtual void Upgrade()
    {

    }





}
