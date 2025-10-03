using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Inventory : Service
{
    [SerializeField] List<Curreny> CurrenciesList;
    public Dictionary<string,float> Currencies {  get; set; }=new Dictionary<string, float>();
    public override void Init()
    {
        base.Init();
        Currencies.Clear();
        InitializeCurrencies();
    }


    private void InitializeCurrencies()
    {

        for (int i = 0; i < CurrenciesList.Count; i++)
        {
            Currencies.Add(CurrenciesList[i].CurrencyID, CurrenciesList[i].DefaultValue);
        }
    }


}
