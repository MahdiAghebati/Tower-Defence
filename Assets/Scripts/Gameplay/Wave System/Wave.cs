using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Wave : ScriptableObject
{
    public List<WaveSectionData> Sections;

    public bool IsFinished {  get; private set; }





    public void StartWave()
    {

    }



}
