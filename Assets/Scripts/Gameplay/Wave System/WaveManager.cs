using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public LevelData levelData;
    void Start()
    {
        StartCoroutine(StartSpwan());
    }



    IEnumerator StartSpwan()
    {
        int CurrentWaveNumber = 0;
        while(CurrentWaveNumber < levelData.Waves.Count)
        {

            for (int i = 0; i < levelData.Waves[CurrentWaveNumber].Sections.Count; i++)
            {
                WaveSectionData CurrentSection = levelData.Waves[CurrentWaveNumber].Sections[i];
                ObjectPooler.SetupPool(CurrentSection.EnemyToSpawn, 1, CurrentSection.EnemyToSpawn.config.Name);

                for (int j = 0;j< CurrentSection.SpawnCount; j++)
                {
                    //Todo Spawn Enemies Here

                    SpawnEnemy(CurrentSection.EnemyToSpawn);
                

                    yield return new WaitForSeconds(levelData.Waves[CurrentWaveNumber].Sections[i].DelayBetweenSpawns);
                }

                yield return new WaitForSeconds(levelData.Waves[CurrentWaveNumber].Sections[i].EndDelay);
            }




            CurrentWaveNumber++;




            if(CurrentWaveNumber!= levelData.Waves.Count-1)
            yield return new WaitForSeconds(levelData.DelayBetweenWaves);
        }


    }




    private void SpawnEnemy(Enemy enemy)
    {
        Enemy tempEnemy = ObjectPooler.DequeueObject<Enemy>(enemy.config.Name);

        tempEnemy.transform.position = transform.position;
        tempEnemy.gameObject.SetActive(true);
    }


}
