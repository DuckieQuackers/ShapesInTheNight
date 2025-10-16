using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject _mainMenu;
    [SerializeField] GameObject _helpMenu;

    public void PlayGame()
    {
        SceneManager.LoadScene("Game Scene");
    }

    public void ExitGame() 
    {
        Application.Quit();
    }

    public void ToggleHelp(bool toggle)
    {
        _mainMenu.SetActive(!toggle);
        _helpMenu.SetActive(toggle);
    }
}
