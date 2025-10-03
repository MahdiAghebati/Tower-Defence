using UnityEngine;
using UnityEngine.UI;

public class EnemyUI : MonoBehaviour
{
    [SerializeField] Image HpFill;
    private Enemy BaseEnemy;

    UIManager uimanager;

    private void Start()
    {
        uimanager = ServiceLocator.Get<UIManager>();
        uimanager.AddWorldSpaceUI(gameObject);
    }
    public void Init(Enemy enemy)
    {
        BaseEnemy = enemy;
        RegisterEnents();


        UpdateHP();
    }



    private void UpdateHP()
    {
        HpFill.fillAmount = BaseEnemy.HP / BaseEnemy.config.MaxHP;
    }


    private void RegisterEnents()
    {
        BaseEnemy.OnDamageRecieved += UpdateHP;
        BaseEnemy.OnDeath += DeregisterEvents;
    }

    private void DeregisterEvents(Enemy e) {

        BaseEnemy.OnDamageRecieved -= UpdateHP;
        BaseEnemy.OnDeath -= DeregisterEvents;
    }

}
