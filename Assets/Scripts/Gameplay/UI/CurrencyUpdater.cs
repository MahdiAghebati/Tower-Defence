
using TMPro;
using UnityEngine;

public class CurrencyUpdater : MonoBehaviour
{
   [SerializeField] string CurrencyID;
    [SerializeField] TMP_Text text;
    [SerializeField] int ModifyValue;
    [SerializeField] string Prefix;
    [SerializeField] string Postfix;

    Inventory inventory;
    private void Awake()
    {
        inventory=ServiceLocator.Get<Inventory>();
        CurrencyManager.OnValueChanged += UpdateText;
    }
    void Start()
    {
        UpdateText();
    }

  private void UpdateText()
    {
        float value = inventory.Currencies[CurrencyID];
        value += ModifyValue;
        text.text =Prefix+ value+Postfix;
    }

    private void OnDestroy()
    {
        CurrencyManager.OnValueChanged -= UpdateText;
    }

}
