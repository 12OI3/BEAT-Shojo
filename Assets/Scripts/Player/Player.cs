using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

public class Player : MonoBehaviour
{

    #region Variables

    [Header("Variables")]
    [SerializeField] public int PlayerID { get; private set; }
    [SerializeField] public PlayerState CurrentState { get; private set; }

    #endregion

    #region Parameters

    [SerializeField] public bool IsRight;
    [SerializeField] public float IsHurt;
    [SerializeField] public bool IsRespawnInvincible;
    [SerializeField] public int IsInvincible;
    [SerializeField] public int IsGrounded;
    [SerializeField] public bool IsAutoMoving;

    [SerializeField] public bool IsMoveInput;
    [SerializeField] public Vector2 MoveInput;
    [SerializeField] public bool JumpInput;
    [SerializeField] public bool DashInput;
    [SerializeField] public bool SpecialInput;

    #endregion

    #region Parameters

    [Header("Parameters")]
    [SerializeField] public float GroundCheckRadius = 0.01f;

    #endregion

    #region Usages

    [Header("Usages")]
    [SerializeField] public SpriteRenderer SpriteRenderer => this.SpriteRenderers[0];
    [SerializeField] public List<SpriteRenderer> SpriteRenderers;
    [SerializeField] public PlayerCharacter CharacterData;
    [SerializeField] public GameObject CharacterHitBox;
    [SerializeField] public GameObject HurtBoxPrefab;
    [SerializeField] public ParticleSystem HurtEffectParticleSystem;
    [SerializeField] public List<GameObject> PlayerIndicators;
    [SerializeField] public List<Material> PlayerOutline;

    #endregion

    #region Components

    [Header("Components")]
    [SerializeField] public Rigidbody2D Rigidbody;
    [SerializeField] public Animator Animator;


    #endregion

    #region Basic Functions

    void Awake()
    {

        this.Rigidbody = this.GetComponentInChildren<Rigidbody2D>();
        this.Animator = this.GetComponent<Animator>();
    }

    void Start()
    {

    }

    void Update()
    {

        this.UpdateState();
        this.UpdateVoiceInput();
    }

    public void Init(int _index)
    {

        this.PlayerID = _index;
        this.PlayerIndicators[_index].SetActive(true);
        this.SpriteRenderer.material = this.PlayerOutline[_index];
    }

    public void EnablePlayer(Vector3 _spawnPoint)
    {

        this.Rigidbody.gameObject.SetActive(true);
        this.Rigidbody.transform.position = _spawnPoint;
        this.Rigidbody.linearVelocity = Vector3.zero;
        this.UpdateDirection(this.PlayerID % 2 == 0 ? 1 : -1);
        this.ToggleInvincible(false);
        this.ToggleHurting(false);
    }

    public void DisablePlayer()
    {
        
        this.Rigidbody.linearVelocity = Vector3.zero;
        this.Rigidbody.gameObject.SetActive(false);
        this.MoveInput = Vector2.zero;
        this.JumpInput = false;
        this.DashInput = false;
        this.SpecialInput = false;
        foreach(PlayerHurtBox hurtBox in this.GetComponentsInChildren<PlayerHurtBox>())
        {
            Destroy(hurtBox.gameObject);
        }
        this.ChangeState(null);
    }

    public void ChangeCharacter(PlayerCharacter _data)
    {
        this.CharacterData = _data;
        this.Animator.runtimeAnimatorController = _data.Animator;
        this.SpriteRenderer.sprite = _data.Character;
    }

    #endregion

    #region Input Functions

    public void TriggerInput(InputType _type, CallbackContext _context)
    {

        switch (_type)
        {

            case InputType.Move:
                if (_context.started)
                    this.IsMoveInput = true;
                else if (_context.canceled)
                    this.IsMoveInput = false;
                this.MoveInput = _context.ReadValue<Vector2>();
                if(this.IsAutoMoving)
                    this.SetAutoWalk();
                Debug.Log("Player " + this.PlayerID + ": Input Move");
                break;

            case InputType.Jump:
                if (_context.started)
                    this.JumpInput = true;
                else if (_context.canceled)
                    this.JumpInput = false;
                Debug.Log("Player " + this.PlayerID + ": Input Jump");
                break;

            case InputType.Dash:
                if (_context.started)
                    this.DashInput = true;
                else if (_context.canceled)
                    this.DashInput = false;
                Debug.Log("Player " + this.PlayerID + ": Input Dash");
                break;

            case InputType.Special:
                if (MicrophoneManager.Instance.IsReady)
                    break;
                if (_context.started)
                    this.SpecialInput = true;
                else if (_context.canceled)
                    this.SpecialInput = false;
                Debug.Log("Player " + this.PlayerID + ": Input Special");
                break;

            default:
                break;
        }
    }

    private void UpdateVoiceInput()
    {
        if (MicrophoneManager.Instance.IsReady)
            this.SpecialInput = MicrophoneManager.Instance.GetLoudnessInput(this.PlayerID);
    }

    public void ToggleAutoMove(bool _on)
    {
        this.IsAutoMoving = _on;
        if(!this.IsMoveInput)
            this.SetAutoWalk();
    }

    public void SetAutoWalk()
    {
        this.MoveInput.x = this.IsAutoMoving ? this.PlayerID == 0 ? 1f : -1f : 0f;
    }

    #endregion

    #region  State Functions

    private void UpdateState()
    {
        this.CurrentState?.UpdateState();
    }

    public void ChangeState(PlayerState _newState)
    {

        this.CurrentState?.OnExit();
        this.CurrentState = _newState;
        Debug.Log("Player " + this.PlayerID + " change state to " + _newState?.ToString());
        this.CurrentState?.OnEnter(this);
    }

    public PlayerState GetState() => this.CurrentState;

    public bool DashChecker()
    {

        if (this.DashInput)
        {
            this.ChangeState(new Dash());
            return true;
        }

        return false;
    }

    public bool IdleChecker()
    {

        if (this.MoveInput.x == 0)
        {
            this.ChangeState(new Idle());
            return true;
        }

        return false;
    }

    public bool MoveChecker()
    {

        if (this.MoveInput.x != 0)
        {
            this.ChangeState(new Move());
            return true;
        }

        return false;
    }

    public bool JumpChecker()
    {

        if (this.IsGrounded > 0 && (this.MoveInput.y > 0 || this.JumpInput))
        {
            this.ChangeState(new Jump());
            return true;
        }
        return false;
    }

    public bool SpecialChecker()
    {
        if (!this.SpecialInput)
            return false;
            
        if (LevelManager.Instance == null)
            return false;
            
        if (LevelManager.Instance.AttackProhibit)
            return false;
            
        if (!this.CheckGround())
        {
            this.ChangeState(new Skill(SkillType.AirSpecial));
            return true;
        }
        else if (this.MoveInput.x != 0)
        {
            this.ChangeState(new Skill(SkillType.ForwardSpecial));
            return true;
        }
        else 
        {
            this.ChangeState(new Skill(SkillType.Special));
            return true;
        }
    }

    public bool AirChecker()
    {

        if (this.IsGrounded > 0 || (this.MoveInput.y <= 0 && !this.JumpInput))
        {
            this.ChangeState(new Air());
            return true;
        }
        return false;
    }

    public bool CheckGround()
    {

        if(LevelManager.Instance == null)
            return false;
        // return Physics2D.CircleCast(this.Rigidbody.transform.position, this.GroundCheckRadius, Vector2.down, LayerMask.GetMask(this.GroundLayerID));
        RaycastHit2D ground = Physics2D.Raycast(this.Rigidbody.transform.position, Vector2.down, this.GroundCheckRadius, LayerMask.GetMask(LevelManager.Instance.GroundLayerID));
        RaycastHit2D platform = Physics2D.Raycast(this.Rigidbody.transform.position, Vector2.down, this.GroundCheckRadius, LayerMask.GetMask(LevelManager.Instance.PlatformLayerID));

        if(this.MoveInput.y < 0)
        {

            async Task IgnorePlatform()
            {
                Collider2D collider = this.GetComponentInChildren<Collider2D>();
                Physics2D.IgnoreCollision(collider, platform.collider, true);
                await Task.Delay(100);
                Physics2D.IgnoreCollision(collider, platform.collider, false);
            }
            _ = IgnorePlatform();
        }
        
        return ground || (platform && this.MoveInput.y >= 0);
    } 
    
    public Vector3 GetHorizontalMovement(bool _isAir = false) => Vector3.right * this.MoveInput * this.CharacterData.MoveSpeed * (_isAir ? this.CharacterData.AirMoveSpeedScale : 1f);

    public void UpdateDirection(int _direction = 0)
    {

        if (_direction > 0)
            this.IsRight = true;
        else if(_direction < 0)
            this.IsRight = false;
        else if(this.Rigidbody.linearVelocity.x > 0)
            this.IsRight = true;
        else if (this.Rigidbody.linearVelocity.x < 0)
            this.IsRight = false;

        foreach(SpriteRenderer spriteRenderer in this.SpriteRenderers)
        {
            
            spriteRenderer.flipX = this.IsRight;
        }
    }

    #endregion

    #region Hit Box & Hurt Box

    public void ToggleAutoWalk()
    {
        this.MoveInput.x = this.PlayerID == 0f ? 1f : -1f;
    }

    public void ToggleInvincible(bool _on)
    {
        this.IsInvincible = _on ? 1 : 0;
        Physics2D.IgnoreLayerCollision(this.gameObject.layer, this.gameObject.layer, _on);
    }

    public void ToggleHurting(bool _on)
    {

        var emission = this.HurtEffectParticleSystem.emission;
        emission.enabled = _on;
        foreach(GameObject ob in LevelManager.Instance.WallObjects)
            Physics2D.IgnoreCollision(this.GetComponentInChildren<Collider2D>(), ob.GetComponent<Collider2D>(), _on);
        // Physics2D.IgnoreCollision(this.GetComponentInChildren<Collider2D>(), LevelManager.Instance.WallObjects[this.PlayerID].GetComponent<Collider2D>(), _on);
        Physics2D.IgnoreLayerCollision(this.gameObject.layer, this.gameObject.layer, _on);
    }

    public void SetHurt( Vector2 _direction)
    {
        this.ChangeState(new Hurt(_direction));
    }

    public List<GameObject> GenerateHurtBox(Skill _skill)
    {

        List<GameObject> boxes = new();
        foreach (HurtBoxData data in _skill.Data.HurtBox)
        {

            GameObject ob = GameObject.Instantiate(this.HurtBoxPrefab, this.Rigidbody.transform);
            ob.transform.localPosition = new Vector3(this.IsRight ? data.PosX : -data.PosX, data.PosY, 0f);
            ob.transform.localScale = new Vector3(data.ScaleX, data.ScaleY, 1f);
            ob.GetComponent<PlayerHurtBox>().Init(_skill, data, this.PlayerID, this.IsRight);
            ob.SetActive(false);
            boxes.Add(ob);
        }

        return boxes;
    }

    public void EnableHurtBox(List<GameObject> _boxes)
    {
        
        foreach (GameObject box in _boxes)
        {

            box.SetActive(true);
        }
    }

    public void DisableHurtBox(List<GameObject> _boxes)
    {
        
        foreach (GameObject box in _boxes)
        {
            
            box.SetActive(false);
        }
    }
    
    public void DestroyHurtBox(List<GameObject> _boxes)
    {
        
        foreach (GameObject box in _boxes)
        {
            Destroy(box);
        }
    }

    #endregion
}

public enum InputType
{
    Move,
    Jump,
    Special,
    Dash,
}
