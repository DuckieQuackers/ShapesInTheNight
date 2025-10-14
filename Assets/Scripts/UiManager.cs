using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;

    [SerializeField] Slider _healthBar;
    [SerializeField] TMP_Text _scoreText;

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
    }
}
