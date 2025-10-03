using UnityEngine;
using UnityEngine.SceneManagement;

public class IngameUI : MonoBehaviour
{
    [SerializeField] GameObject TowersPanel;
    [SerializeField] GameObject TowerButtonPrefab;
    [SerializeField] Transform TowerButtonsParent;

    [SerializeField] GameObject WinPanel;
    [SerializeField] GameObject LosePanel;

    DataService dataService;
    private void Start()
    {
        dataService=ServiceLocator.Get<DataService>();
        SetupTowerBtns();
    }


    private void SetupTowerBtns()
    {
        for (int i = 0; i < dataService.Towers.Count; i++)
        {
            TowerButton tb=Instantiate(TowerButtonPrefab,TowerButtonsParent).GetComponent<TowerButton>();

            tb.Init(dataService.Towers[i]);

        }
    }


    public void SetTowersPanel(bool State)
    {
        TowersPanel.SetActive(State);
    }

    public void PlayerWin()
    {
        WinPanel.SetActive(true);
    }


    public void PlayerLose()
    {
        LosePanel.SetActive(true);
    }



    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
