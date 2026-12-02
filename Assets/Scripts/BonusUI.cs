using UnityEngine;
using TMPro;
public class BonusUI : MonoBehaviour
{
    private TextMeshProUGUI bonusText;

    
    void Start()
    {
        bonusText = GetComponent<TextMeshProUGUI>();
    }

    
    public void updateBonusText(BrojBonusa brojBonusa)
    {
        bonusText.text = brojBonusa.numberOfBonuses.ToString();
    } 
}
