using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    PlayerController _playerScript;
    GameObject _playerObject;
    float _gameTime;

    [SerializeField][Range(30f, 180f)] float _difficultyCurve;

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
        
    }


    void Update()
    {
        _gameTime += Time.deltaTime;
    }

    public float GetSpawnChance()
    {
        return -(_difficultyCurve / (_gameTime + _difficultyCurve)) + 1.0f;
    }
}
