using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class DataService : Service
{

    public List<Tower> Towers;

    public List<Enemy> Enemys;


    //private UpdateService updateservice;

    //public override void Init()
    //{
    // updateservice=ServiceLocator.Get<UpdateService>();
    //    updateservice.OnUpdate += Update;
    //}

    //private void Update()
    //{
    //    Debug.Log("Updating");
    //}
   

}
