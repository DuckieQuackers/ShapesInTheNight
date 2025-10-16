using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    PlayerController _playerScript;
    GameObject _playerObject;
    float _gameTime;
    [SerializeField] GameObject _shadowPrefab;

    //Difficulty curve is the number of seconds it takes for many difficulty scaling variables to reach half their maximum value
    [SerializeField][Range(60f, 600f)] float _difficultyCurve;
    [SerializeField] float _spawnCoolDown;
    [SerializeField] float _numberOfEnemySpawns;
    [SerializeField] float _numberOfEnemySpread;
    [SerializeField] float _spawnCooldownReduction;
    [SerializeField] float _spawnCooldownSpread;
    [SerializeField] int _maxShadowCount;
    [SerializeField] List<AudioClip> _shadowSpawnSounds;
    int _shadowCount;
    float _spawnTimer;
    float _playerScore;
    bool _paused;

    public float GameTime { get { return _gameTime; } }
    public PlayerController PlayerController { get { return _playerScript; } }
    public GameObject PlayerObject { get { return _playerObject; } }

    private void Awake()
    {
        Instance = this;
        _playerObject = GameObject.FindWithTag("Player");
        _playerScript = _playerObject.GetComponent<PlayerController>();
    }

    void Start()
    {
        SpawnShadows();
    }


    void Update()
    {
        _gameTime += Time.deltaTime;
        _spawnTimer -= Time.deltaTime;

        if (_spawnTimer <= 0)
            SpawnShadows();
    }

    public float GetDifficultyValue()
    {
        return -(_difficultyCurve / (_gameTime + _difficultyCurve)) + 1;
    }

    void SpawnShadows()
    {
        float number_of_enemies = GetDifficultyValue() * _numberOfEnemySpawns  + Random.Range(0, _numberOfEnemySpread);


        if (_shadowCount < _maxShadowCount)
            AudioManager.Instance.PlayAudioClip(_shadowSpawnSounds, 1);

        for (int i = 0;  i < number_of_enemies; i++)
        {
            if(_shadowCount >= _maxShadowCount)
                break;

            Vector3 spawn_pos = Camera.main.ViewportToWorldPoint(new Vector2(Random.value, Random.value));
            spawn_pos.z = 0;
            Instantiate(_shadowPrefab, spawn_pos, Quaternion.identity);
            _shadowCount++;
        }

        _spawnTimer = _spawnCoolDown + Random.Range(-_spawnCooldownSpread, _spawnCooldownSpread) - (GetDifficultyValue() * _spawnCooldownReduction);
    }

    public void AwardPoints(float points)
    {
        _playerScore += points;
        UiManager.Instance.UpdateScoreCounter(_playerScore);
    }

    public void ReportShadowDeath()
    {
        _shadowCount--;
    }

    public void TogglePause()
    {
        _paused = !_paused;

        UiManager.Instance.TogglePauseMenu(_paused);

        if( _paused )
            Time.timeScale = 0.0f;
        else
            Time.timeScale = 1.0f;
    }
    public void TogglePause(bool toggle)
    {
        _paused = toggle;

        UiManager.Instance.TogglePauseMenu(_paused);

        if (_paused)
            Time.timeScale = 0.0f;
        else
            Time.timeScale = 1.0f;
    }

    public void GameOver()
    {
        Time.timeScale = 0.0f;
        UiManager.Instance.ToggleGameOverMenu(true);
    }
}
