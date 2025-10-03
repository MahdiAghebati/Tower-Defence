using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ServiceBootstrapper : MonoBehaviour
{
    [SerializeField]
    public List<Service> Services = new List<Service>();

    [SerializeField]
    public List<MonoBehaviour> Utilities = new List<MonoBehaviour>();



    private void Awake()
    {

      


        RegisterServieces();
        InitServices();
    }


    private void RegisterServieces()
    {

        for (int i = 0; i < Services.Count; i++)
        {
            ServiceLocator.Register(Services[i]);
        }

        for (int i = 0; i < Utilities.Count; i++)
        {
            ServiceLocator.Register(Utilities[i]);
        }

    }


    private void InitServices()
    {
        for (int i = 0; i < Services.Count; i++)
        {
            Services[i].Init();
        }
    }


}
