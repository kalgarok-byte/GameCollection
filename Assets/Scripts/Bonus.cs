using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class Bonus : MonoBehaviour
{
    public AudioClip collectSound;
    public void OnTriggerEnter(Collider other)
    {
        
        BrojBonusa brojBonusa = other.GetComponent<BrojBonusa>();
        
        if (brojBonusa != null) 
        {
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound,transform.position);
            }
            brojBonusa.BonusCollected();
            gameObject.SetActive(false);
        }
    }

}
