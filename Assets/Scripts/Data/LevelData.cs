using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class LevelData : ScriptableObject
{
    public int LevelIndex;
    public float DelayBetweenWaves;
    public List<Wave> Waves;
}
