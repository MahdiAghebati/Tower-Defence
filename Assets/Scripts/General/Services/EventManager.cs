using System;
using UnityEngine;

//[DefaultExecutionOrder(-20)]
public class EventManager : MonoBehaviour
{
  //public static EventManager Instance;


    public  static void ExecuteEvent(Action _event)
    {
      

        if (_event != null)
        {
          //  print("Executing:" + _event.Method);
            _event.Invoke();
        }
    }

    public static  void ExecuteEvent<T>(Action<T> _event,T param)
    {
       

        if (_event != null)
        {
         //   print("Executing T:" + _event.Method);
            _event(param);
           // _event.Invoke(param);
        }
    }


}
