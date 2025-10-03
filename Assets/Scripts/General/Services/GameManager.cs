using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private int TotalEnemyCount;
    private int KilledEnemies;

    public static event Action OnGameFinished;
    WaveManager waveManager;
    IngameUI gameUI;
    private void Awake()
    {
        Application.targetFrameRate = 60;

        waveManager=ServiceLocator.Get<WaveManager>();
        gameUI=ServiceLocator.Get<IngameUI>();

        TotalEnemyCount=GetTotalEnemies();
    }



    private int GetTotalEnemies()
    {
        int total = 0;

        for (int i = 0; i < waveManager.levelData.Waves.Count; i++)
        {

            for (int j = 0; j < waveManager.levelData.Waves[i].Sections.Count; j++)
            {
                total += waveManager.levelData.Waves[i].Sections[j].SpawnCount;

            }

        }

        return total;

    }


    public void EnemyKilled()
    {
        KilledEnemies++;
        CheckWinCondition();
    }



    private void CheckWinCondition()
    {
        if(KilledEnemies==TotalEnemyCount)
        {
            FinishGame();
            gameUI.PlayerWin();
        }
    }

    public void PlayerLose()
    {
        
        FinishGame();
        gameUI.PlayerLose();
    }


    private void FinishGame()
    {
        EventManager.ExecuteEvent(OnGameFinished);
        OnGameFinished = null;
    }
}
