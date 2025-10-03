using System;
using System.Collections.Generic;
using UnityEngine;

public class ServiceLocator : MonoBehaviour
{


    private static Dictionary<Type,object> Services = new Dictionary<Type, object>();



    public static void Register(object service)
    {
       
        Services[service.GetType()] = service;
      //  print(service.GetType() + " Registered");
    }


  

    public static void UnRegister<T>(T service) where T : class
    {
        if (Services.TryGetValue(typeof(T), out object s))
            Services.Remove(typeof(T));
    }


    public static T Get<T>()where T: class
    {
       
        if(Services.ContainsKey(typeof(T)))
            return Services[typeof(T)] as T; 



       throw new Exception($"Service {typeof(T).Name} Does not Exist!");
    }
}
