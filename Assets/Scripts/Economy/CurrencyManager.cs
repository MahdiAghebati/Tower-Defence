using System;
using UnityEngine;
using UnityEngine.Events;


public class CurrencyManager : MonoBehaviour
{

    public static event Action OnValueChanged;


    Inventory inventory;
    private void Awake()
    {
        inventory=ServiceLocator.Get<Inventory>();
    }


    public  float AddCurrency(PurchaseData data) { 
    
      
        inventory.Currencies[data.Currency] += data.Price;


        EventManager.ExecuteEvent(OnValueChanged);
        return inventory.Currencies[data.Currency];
    
    }


    public  float Purchase(PurchaseData data,UnityAction OnSucceed,UnityAction OnFailed)
    {

      

        if (inventory.Currencies[data.Currency] - data.Price  >= 0) {
            inventory.Currencies[data.Currency]-=data.Price;
            OnSucceed();
            EventManager.ExecuteEvent(OnValueChanged);
        }
        else
        {
            OnFailed();
        }
       

       
        return inventory.Currencies[data.Currency];

    }


   

}
