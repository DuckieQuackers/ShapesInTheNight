using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;

    [SerializeField] Slider _healthBar;
    [SerializeField] TMP_Text _scoreText;
    [SerializeField] TMP_Text _gameOverScoreText;
    [SerializeField] GameObject _pauseMenu;
    [SerializeField] GameObject _gameOverMenu;

    private void Awake()
    {
        Instance = this;
    }

    public void InitUI()
    {
        UpdateHealthBar(1);
        UpdateScoreCounter(0);
    }

    public void UpdateHealthBar(float value)
    {
        _healthBar.value = value;
    }

    public void UpdateScoreCounter(float value)
    {
        _scoreText.text = "Score: " + value;
        _gameOverScoreText.text = "Final score: " + value;
    }

    public void TogglePauseMenu(bool toggle)
    {
        _pauseMenu.SetActive(toggle);
    }
    public void ToggleGameOverMenu(bool toggle)
    {
        _gameOverMenu.SetActive(toggle);
    }

    public void Resume()
    {
        GameManager.Instance.TogglePause(false);
    }

    public void Restart()
    {
        ToggleGameOverMenu(false);
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
