using System.Linq;
using UnityEngine;
using UnityEngine.Animations;

public class TowerLooker : looker
{

    [SerializeField] Tower tower;
    public override void Awake()
    {
        base.Awake();
        RegisterLookEvents();
    }

    public override void RegisterLookEvents()
    {
      tower.OnEnemyEntered += UpdateLookTarget;
      tower.OnEnemyRemoved += UpdateLookTarget;
    }


  public  override void UpdateLookTarget()
    {
        if (tower.InRangeEnemies.Count > 0)
        {

            lookComponent.enabled = true;
            ConstraintSource target = new ConstraintSource();
            target.sourceTransform = tower.InRangeEnemies[0].transform;
            target.weight = 1;
            if (lookComponent.sourceCount > 0)
            {
                lookComponent.SetSource(0, target);
            }
            else
            {
                lookComponent.AddSource(target);
            }
        }
        else
        {
            lookComponent.enabled = false;
        }
    }
}
