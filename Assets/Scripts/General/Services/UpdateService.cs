using System;
using UnityEngine;

public class UpdateService : MonoBehaviour
{
    public event Action OnUpdate;

   

    void Update()
    {
        EventManager.ExecuteEvent(OnUpdate);

      //  print("Updating");
    }
}
