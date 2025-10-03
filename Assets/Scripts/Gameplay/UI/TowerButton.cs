using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerButton : MonoBehaviour
{
    [SerializeField] Image IconImg;
    [SerializeField] TMP_Text NameText;
    [SerializeField] TMP_Text PriceText;
    Tower towerInstance;

  CurrencyManager currencyManager;
    UIManager uiManager;
    IngameUI ingameUI;

    private void Awake()
    {
        currencyManager=ServiceLocator.Get<CurrencyManager>();
        uiManager=ServiceLocator.Get<UIManager>();
        ingameUI=ServiceLocator.Get<IngameUI>();
    }

    public void Init(Tower tower)
    {
        towerInstance = tower;
        NameText.text=towerInstance.config.Name;
        PriceText.text = towerInstance.config.PurchaseData.Price.ToString();
        IconImg.sprite = towerInstance.config.Icon;
    }



    public void Purchase()
    {
        currencyManager.Purchase(towerInstance.config.PurchaseData, () =>
        {
            // On Succeed
            uiManager.SelectedTowerSpawner.Spawn(towerInstance);
            ingameUI.SetTowersPanel(false);

        }, () =>
        {
            // On Failed

        });
    }
    
}
