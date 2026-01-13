
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    #region Variables

    [Header("Variables")]
    [SerializeField] public bool AttackProhibit = false;
    [SerializeField] public bool IsLevelRunning = false;
    [SerializeField] public float LevelTimer;
    [SerializeField] public float LevelDiff;
    [SerializeField] public float LevelResult;

    #endregion

    #region Parameters

    [Header("Parameters")]
    [SerializeField] public string GroundLayerID = "Ground";
    [SerializeField] public string PlatformLayerID = "Platform";
    [SerializeField] public string WallLayerID = "Wall";
    [SerializeField] public int AnnounceTimeGap = 2000;
    [SerializeField] public int ReadyTimeGap = 1000;
    [SerializeField] public int GoTimeGap = 500;
    [SerializeField] public int EndTimeGap = 5000;
    [SerializeField] public float LevelTime = 60f;
    [SerializeField] public float LevelIntense = 10f;
    [SerializeField] public float WinDistance = 80f;
    [SerializeField] public float HitStun = 30f;
    [SerializeField] public float FlyPower = 30f;

    [SerializeField] public float RespawnTime = 1f;
    [SerializeField] public float RespawnHanging = 2f;
    [SerializeField] public float DeadPushBack = 0.5f;
    [SerializeField] public float ReturnMoveSpeed = 0.5f;

    #endregion

    #region Usages Resources

    [Header("Usages")]
    [SerializeField] public GameObject AnnounceText;
    [SerializeField] public GameObject ReadyText;
    [SerializeField] public GameObject GoText;
    [SerializeField] public GameObject Environment;
    [SerializeField] public List<GameObject> WallObjects;
    [SerializeField] public Transform FullViewAnchor;
    [SerializeField] private List<Transform> SpawnPoints;

    #endregion


    void Start()
    {

        this.AttackProhibit = true;
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && this.IsLevelRunning)
            PlayerManager.Instance.ReviveAllPlayer(this.SpawnPoints);
    }

    public async Task LevelFlow(Mode _mode)
    {

        SoundManager.Instance.StartCombatBGM();
        CameraManager.Instance.InitLevelCamera();
        PlayerManager.Instance.ReviveAllPlayer(this.SpawnPoints);
        this.LevelResult = 0f;
        this.LevelDiff = 0f;
        this.LevelTimer = this.LevelTime;
        float timeSpeed = _mode == Mode.PRACTICE ? 0f : 1f;

        SoundManager.Instance.StartSFX("Positive UI Feedback 1");
        this.AnnounceText.SetActive(true);
        await Task.Delay(this.AnnounceTimeGap);
        this.AnnounceText.SetActive(false);

        SoundManager.Instance.StartSFX("Positive UI Feedback 1");
        this.ReadyText.SetActive(true);
        await Task.Delay(this.ReadyTimeGap);
        this.ReadyText.SetActive(false);

        this.AttackProhibit = false;
        SoundManager.Instance.StartSFX("victory2");
        SoundManager.Instance.StartSFX("new_stage_on", 8);

        this.GoText.SetActive(true);
        await Task.Delay(this.GoTimeGap);
        this.GoText.SetActive(false);

        this.IsLevelRunning = true;

        while (Mathf.Abs(this.LevelResult) < 1f && !Input.GetKeyDown(KeyCode.Q))
        {
            this.LevelResult = this.transform.position.x / this.WinDistance;
            this.LevelTimer -= timeSpeed * Time.deltaTime;
            if(this.LevelTimer <= this.LevelIntense)
            {
                SoundManager.Instance.ChangeBGMPitch(1.2f);
            }
            if (this.LevelTimer <= 0f)
            {
                this.LevelTimer = 0f;
                break;
            }
            await Task.Yield();
        }
        
        this.PlayerAutoWalk(true, false);
        this.PlayerAutoWalk(false, false);
        
        this.AttackProhibit = true;

        this.IsLevelRunning = false;

        if (LevelResult > 1f)
            this.LevelResult = 1f;
        else if (this.LevelResult < -1f)
            this.LevelResult = -1f;
        else
        {

            SoundManager.Instance.StartSFX("time_up2", 8);
            await EffectManager.Instance.TimeIsUpEffectFlow(CameraManager.Instance.Cameras[0]);
            if (LevelResult > 0f)
                this.LevelResult = 1f;
            else if (this.LevelResult < -0f)
                this.LevelResult = -1f;
            else
                this.LevelResult = UnityEngine.Random.Range(0, 2) == 1 ? 1f : -1f;
        }

        CameraManager.Instance.FocusWinner(PlayerManager.Instance.Players[this.LevelResult == 1f ? 1 : 0].Rigidbody.transform);
        SoundManager.Instance.StartSFX("victory1_");

        int time = this.EndTimeGap;

        int name = (int)(SoundManager.Instance.StartSFX(PlayerManager.Instance.Players[this.LevelResult == -1f ? 1 : 0].CharacterData.CharacterNameSFX, 8) * 1000);
        await Task.Delay(name);

        int gap = SoundManager.Instance.SoundWaitGap;
        await Task.Delay(gap);
        
        int win = (int)(SoundManager.Instance.StartSFX("Win", 8) * 1000);
        await Task.Delay(win);
        
        await Task.Delay(time - name - gap - win);

        SoundManager.Instance.StopCombatBGM();

        await MenuManager.Instance.FromGameBackToCharacter();

        CameraManager.Instance.RemoveAllCinemachineTargetGroup();
        PlayerManager.Instance.DisableAllPlayer();
    }

    public async Task PlayerKill(int _player)
    {

        float sign = _player % 2 == 0 ? -1 : 1;
        this.LevelDiff += this.DeadPushBack * sign;

        this.PlayerAutoWalk(sign == 1, true);

        float timer = this.RespawnTime;
        while(timer >= 0f && this.LevelDiff != this.LevelResult)
        {
            await Task.Yield();
            timer -= Time.deltaTime;
            if ((sign > 0 && this.LevelDiff < this.LevelResult) || (sign < 0 && this.LevelDiff > this.LevelResult))
                this.LevelDiff = this.LevelResult;
            this.FollowPlayer();
        }

        while(this.LevelDiff != this.LevelResult)
        {
            await Task.Yield();
            this.LevelDiff -= this.ReturnMoveSpeed * Time.deltaTime * sign;
            if ((sign > 0 && this.LevelDiff < this.LevelResult) || (sign < 0 && this.LevelDiff > this.LevelResult))
                this.LevelDiff = this.LevelResult;
            this.FollowPlayer();
        }
        
        this.PlayerAutoWalk(sign == 1, false);

        if(Mathf.Abs(this.LevelResult) < 1f)
            await PlayerManager.Instance.RevivePlayer(_player, this.GetSpawnPointPosition(_player));
    }

    public void PlayerAutoWalk(bool _isPlayer1, bool _on)
    {
        
        PlayerManager.Instance.Players[ _isPlayer1? 0 : 1].ToggleAutoMove(_on);
    }

    public void FollowPlayer()
    {

        if (this.LevelDiff != this.LevelResult)
        {
            
            int id = this.LevelDiff < this.LevelResult? 1 : 0;
            Player target = PlayerManager.Instance.Players[id];
            if(target.GetState().GetType() == typeof(Hurt) || target.GetState().GetType() == typeof(Dead))
                return;
            float x = target.Rigidbody.transform.position.x - this.SpawnPoints[id].localPosition.x;
            this.transform.position =
                this.LevelDiff < this.LevelResult?
                    Mathf.Min(this.transform.position.x, x) * Vector3.right : 
                    Mathf.Max(this.transform.position.x, x) * Vector3.right;
        }
    }

    public Vector3 GetSpawnPointPosition(int _player) => this.SpawnPoints[_player % PlayerManager.Instance.Players.Count].position;

    #region Singleton

    private static LevelManager _instance;
    public static LevelManager Instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<LevelManager>();
            }
            return _instance;
        }
    }

    #endregion
}