using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    PlayerController _playerScript;
    GameObject _playerObject;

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
        
    }
}
