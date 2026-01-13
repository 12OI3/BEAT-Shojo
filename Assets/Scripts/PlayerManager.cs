using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class PlayerManager : MonoBehaviour
{

    #region Variables

    [Header("Variables")]
    [SerializeField] public List<Player> Players;
    [SerializeField] public List<int> Controllers;

    #endregion

    #region Parameters

    [Header("Parameters")]
    public int MaxPlayer = 2;

    #endregion

    #region Usages Resources

    [Header("Usages")]
    [SerializeField] public List<PlayerCharacter> Characters;
    [SerializeField] private GameObject PlayerPrefab;

    #endregion

    #region Basic Functions

    void Awake()
    {

    }

    void Start()
    {

        this.Init();
        
        this.PlayerChangeCharacter(0, 0);
        this.PlayerChangeCharacter(1, 0);
        this.PlayerChangeCharacter(2, 0);
        this.PlayerChangeCharacter(3, 0);
    }

    void Update()
    {

        this.UpdateController();

        // Temp character selection
        // if (Input.GetKeyDown(KeyCode.Q))
        //     this.PlayerChangeCharacter(0, 0);
        // if (Input.GetKeyDown(KeyCode.W))
        //     this.PlayerChangeCharacter(0, 1);
        // if (Input.GetKeyDown(KeyCode.A))
        //     this.PlayerChangeCharacter(1, 0);
        // if (Input.GetKeyDown(KeyCode.S))
        //     this.PlayerChangeCharacter(1, 1);
        // if (Input.GetKeyDown(KeyCode.E))
        //     this.PlayerChangeCharacter(2, 0);
        // if (Input.GetKeyDown(KeyCode.R))
        //     this.PlayerChangeCharacter(2, 1);
        // if (Input.GetKeyDown(KeyCode.D))
        //     this.PlayerChangeCharacter(3, 0);
        // if (Input.GetKeyDown(KeyCode.F))
        //     this.PlayerChangeCharacter(3, 1);
    }

    private void Init()
    {

        this.Players = new();
        this.Controllers = new();
        while (this.MaxPlayer > this.Players.Count)
        {

            GameObject ob = Instantiate(this.PlayerPrefab, this.transform);
            Player player = ob.GetComponent<Player>();
            int id = this.Players.Count;
            player.Init(id);
            this.Players.Add(player);
            this.Controllers.Add(-1);
        }

        this.DisableAllPlayer();
    }
    
    public PlayerCharacter PlayerChangeCharacter(int _playerID, int _characterID)
    {

        if (_playerID >= this.MaxPlayer)
            return null;
        this.Players[_playerID].ChangeCharacter(this.Characters[_characterID % this.Characters.Count]);
        return this.Characters[_characterID % this.Characters.Count];
    }

    private void UpdateController()
    {

        List<int> cur = this.Controllers;
        List<int> exist = new();
        foreach (Gamepad gamepad in Gamepad.all)
        {
            exist.Add(gamepad.deviceId);
        }

        for (int i = 0; i < cur.Count; i++)
        {
            if (!exist.Contains(cur[i]))
            {
                cur[i] = -1;
            }
            if (cur[i] == -1)
            {
                foreach (int id in exist)
                {
                    if (!cur.Contains(id))
                    {
                        cur[i] = id;
                    }
                }
            }
        }

        this.Controllers = cur;
    }

    public void ReviveAllPlayer(List<Transform> _spawnPoints)
    {
        
        for(int i = 0; i < this.Players.Count; i++)
        {
            _ = this.RevivePlayer(i, _spawnPoints[i%2].position);
        }
    }

    public async Task RevivePlayer(int _id, Vector3 _spawnPoint)
    {

        Player player = this.Players[_id];
        player.EnablePlayer(_spawnPoint);
        await Task.Delay(100);
        player.ChangeState(new Air(LevelManager.Instance.RespawnHanging));
        SoundManager.Instance.StartSFX("SHOW1");
        if (CameraManager.Instance.FindCinemachineTargetGroup(player.Rigidbody.transform) == -1)
            CameraManager.Instance.AddCinemachineTargetGroup(player.Rigidbody.transform);
    }
    
    public void DisableAllPlayer()
    {
        
        for(int i = 0; i < this.Players.Count; i++)
        {
            this.Players[i].DisablePlayer();
        }
    }

    #endregion

    #region Singleton

    private static PlayerManager _instance;
    public static PlayerManager Instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<PlayerManager>();
            }
            return _instance;
        }
    }

    #endregion
}
