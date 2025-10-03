using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
   public static Dictionary<string,Component> PoolLookup=new Dictionary<string, Component> ();
    public static Dictionary<string,Queue<Component>> PoolDictionary=new Dictionary<string, Queue<Component>> ();


   


    public static void EnqueueObject<T>(T item,string name) where T : Component
    {
        if(!item.gameObject.activeSelf) return;

        item.transform.position= Vector3.zero;
        PoolDictionary[name].Enqueue(item);
        item.gameObject.SetActive(false); 
    }

    public static T DequeueObject<T>(string key)where T : Component
    {
        

        if (PoolDictionary[key].TryDequeue(out var item))
        {
            if(item != null && !item.gameObject.activeSelf)
            return (T)item;
        }

        return (T)EnqueueNewInstance(PoolLookup[key],key);
    }


    public static T EnqueueNewInstance<T>(T item,string key) where T : Component
    {
        T newInstance =Instantiate(item);
        newInstance.gameObject.SetActive(false);
        newInstance.transform.position= Vector3.zero;
        PoolDictionary [key].Enqueue(newInstance);
        return newInstance;
    }


    public static void SetupPool<T>(T pooledItemPrefab,int poolSize,string dictionaryerntry)where T : Component
    {
        if (PoolDictionary.ContainsKey(dictionaryerntry)) return;

       // print(dictionaryerntry + " Added");
        PoolDictionary.Add(dictionaryerntry, new Queue<Component>());

        PoolLookup.Add(dictionaryerntry, pooledItemPrefab);

        for (int i = 0; i < poolSize; i++)
        {
            T pooledInstance = Instantiate(pooledItemPrefab);
            pooledInstance.gameObject.SetActive(false);
            PoolDictionary[dictionaryerntry].Enqueue((T)pooledInstance);
        }
    }



   
}
