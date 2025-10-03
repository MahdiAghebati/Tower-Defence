using TMPro;
using UnityEngine;

public class PlayerBase : MonoBehaviour,IDamagable
{
    public int Lives;
    public static PlayerBase Instance;
    [SerializeField] TeamTag.Team Team;
    [SerializeField] TMP_Text LivesTxt;
    GameManager gamemanager;

    private void Awake()
    {
        Instance = this;
        gamemanager=ServiceLocator.Get<GameManager>();
    }
    public void TakeDamage(float damage)
    {

       if(Lives > 1)
        {
            Lives--;
        }
        else
        {
            Lives--;
            gamemanager.PlayerLose();
        }

        UpdateLivestext();
    }



    private void UpdateLivestext()
    {
        LivesTxt.text = Lives.ToString();
    }


    public TeamTag.Team GetTeam()
    {
       return Team;
    }
}
