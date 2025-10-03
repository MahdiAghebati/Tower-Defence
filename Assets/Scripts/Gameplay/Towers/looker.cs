using System.Linq;
using UnityEngine;
using UnityEngine.Animations;

[RequireComponent (typeof(LookAtConstraint))]
public class looker : MonoBehaviour
{
    public LookAtConstraint lookComponent;
    [SerializeField] Transform Target;


    public virtual void Awake()
    {

    }



    public virtual void RegisterLookEvents()
    {
       
    }


    public virtual void UpdateLookTarget()
    {
        ConstraintSource target = new ConstraintSource();
        target.sourceTransform = Target;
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
}
