using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BrojBonusa : MonoBehaviour
{
    public int numberOfBonuses { get; private set; }
    public UnityEvent<BrojBonusa> OnBonusCollected;

    public void BonusCollected()
    {
        numberOfBonuses++;
        OnBonusCollected.Invoke(this);
        BonusUI ui = FindFirstObjectByType<BonusUI>();
        if (ui != null)
        {
            ui.updateBonusText(this);
        }
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.AddBonus();
        }
    }
}
