using UnityEngine;

public class TowerSpawner : MonoBehaviour
{

    public Tower CurrentTower {  get; private set; }


    UIManager uimanager;
    private void Awake()
    {
        uimanager=ServiceLocator.Get<UIManager>();
    }


    public void Spawn(Tower _tower)
    {
        CurrentTower= _tower;

     GameObject towerobject=   Instantiate(_tower.gameObject,transform);
        towerobject.transform.localPosition=new Vector3(0,towerobject.transform.localPosition.y,0);
    }




    private void OnMouseUpAsButton()
    {
       if(CurrentTower == null) { 

        uimanager.SelectTowerSpawner(this);
        }
        else
        {
            //Todo Show Upgrade or Sell Panel
        }
    }
}
