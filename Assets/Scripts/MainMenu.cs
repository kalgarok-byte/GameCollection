using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject howToPlayPanel;
    public GameObject mainMenuPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void StartGame() {
        SceneManager.LoadScene("SampleScene");
    }
    public void ShowHowToPlay() {
        howToPlayPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
    }
    public void HideHowToPlay() {
        howToPlayPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
    public void QuitGame()
    {
        Debug.Log("Quit pressed!!!");
        Application.Quit();
    }


  
}
