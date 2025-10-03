using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class UIManager : Service
{
    public TowerSpawner SelectedTowerSpawner { get; private set; }

    private List<GameObject> WorldSpaceUIs = new List<GameObject>();
    private Camera maincam;

    UpdateService updateService;
    IngameUI ingameUI;
    public override void Init()
    {
        base.Init();
        WorldSpaceUIs = new List<GameObject>();
        ingameUI=ServiceLocator.Get<IngameUI>();
        updateService=ServiceLocator.Get<UpdateService>();
        updateService.OnUpdate += Update;
        maincam = Camera.main;
    }


    public void SelectTowerSpawner(TowerSpawner spawner)
    {
        SelectedTowerSpawner = spawner;
        ingameUI.SetTowersPanel(true);
    }


    void Update()
    {
        FixUIsRotation();
    }



    public void AddWorldSpaceUI(GameObject ui)
    {
        WorldSpaceUIs.Add(ui);
    }


    private void FixUIsRotation()
    {
        for (int i = 0; i < WorldSpaceUIs.Count; i++)
        {
            WorldSpaceUIs[i].transform.LookAt(WorldSpaceUIs[i].transform.position + maincam.transform.rotation * Vector3.forward, maincam.transform.rotation * Vector3.up);

        }
    }



}
