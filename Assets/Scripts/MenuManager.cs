using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.InputSystem.InputAction;

public class MenuManager : MonoBehaviour
{

    public bool IsTransitioning;
    public bool IsMoveInputPressing;
    public List<bool> IsExecuting;
    public Animator Animator;
    public MenuState CurrentState;
    public LevelMode CurrentLevelMode;
    public bool IsOutsideGame => this.CurrentState != MenuState.Game;

    [Tooltip("Level Mode Usages")]
    public TextMeshProUGUI LevelModeName;
    public Image LevelModePreview;
    [SerializeField] public List<LevelMode> Modes;

    [Tooltip("Charater UI Usages")]
    public List<int> CharacterID;
    public List<TextMeshProUGUI> CharacterNames;
    // public List<TextMeshProUGUI> CharacterInfos;
    public List<TextMeshProUGUI> CharacterTypeTexts;
    public List<TextMeshProUGUI> CharacterEaseOfUseTexts;
    public List<Image> CharacterIcons;
    // public List<Transform> CharacterSpeed;
    // public List<Transform> CharacterRange;
    public List<GameObject> ReadyObject;

    void Start()
    {

        this.IsExecuting = new();
        this.CurrentState = MenuState.Title;
        this.Animator = this.GetComponent<Animator>();
        this.ResetCharacterSelection();
        
        async Task DelayTitleSFX()
        {
            await Task.Delay(this.GetCurrentAnimationTime());
            SoundManager.Instance.StartSFX("beatshojo_05");
        }
        _ = DelayTitleSFX();
    }

    public bool MoveInput(int _id, CallbackContext _context)
    {

        if (!this.IsOutsideGame)
            return false;
        if (_context.canceled)
        {
            this.IsMoveInputPressing = false;
            return true;
        }
        if(!_context.performed)
            return true;
        if(this.IsMoveInputPressing)
            return true;
        if (this.IsTransitioning)
            return true;

        this.IsMoveInputPressing = true;

        switch (this.CurrentState)
        {
            case MenuState.Title:
                // nothing
                break;
            case MenuState.Levels:
                this.SwitchLevelMode();
                break;
            case MenuState.Characters:
                if (!this.ReadyObject[_id].activeSelf)
                    this.SetCharacter(_id);
                break;
            case MenuState.Game:
                // nothing
                break;
            default:
                break;
        }

        SoundManager.Instance.StartSFX("Confirm");

        return true;
    }

    public bool Confirm(int _id, CallbackContext _context)
    {
        if (!this.IsOutsideGame)
            return false;
        if(!_context.performed)
            return true;
        if (this.IsTransitioning)
            return true;

        switch (this.CurrentState)
        {
            case MenuState.Title:
                _ = this.Next();
                break;
            case MenuState.Levels:
                _ = this.Next();
                this.ResetCharacterSelection();
                break;
            case MenuState.Characters:
                int time = 0;
                if(this.ReadyObject[_id].activeSelf == false)
                    time = (int)(SoundManager.Instance.StartSFX(PlayerManager.Instance.Players[_id].CharacterData.CharacterNameSFX) * 1000);
                this.ReadyObject[_id].SetActive(true);
                if(this.ReadyObject[0].activeSelf && this.ReadyObject[1].activeSelf)
                    _ = this.Next(time);
                break;
            case MenuState.Game:
                // nothing
                break;
            default:
                break;
        }

        SoundManager.Instance.StartSFX("Confirm");
        
        return true;
    }
    
    public bool Cancel(int _id, CallbackContext _context)
    {

        if (!this.IsOutsideGame)
            return false;
        if(!_context.performed)
            return true;
        if (this.IsTransitioning)
            return true;

        switch (this.CurrentState)
        {
            case MenuState.Title:
                _ = this.Previous();
                break;
            case MenuState.Levels:
                _ = this.Previous();
                break;
            case MenuState.Characters:
                if (!this.ReadyObject[0].activeSelf && !this.ReadyObject[1].activeSelf)
                    _ = this.Previous();
                else
                    this.ReadyObject[_id].SetActive(false);
                break;
            case MenuState.Game:
                // nothing
                break;
            default:
                break;
        }

        SoundManager.Instance.StartSFX("Cancel");
            
        return true;
    }

    public async Task Next(int _delay = 0)
    {

        if (this.IsTransitioning)
            return;
        if (this.CurrentState == MenuState.Game)
            return;

        Action extra = null;
        void EnterTask()
        {
            switch (this.CurrentState)
            {
                case MenuState.Levels:
                    this.SwitchLevelMode(1);
                    break;
                case MenuState.Characters:
                    foreach(var ready in this.ReadyObject)
                    {
                        ready.SetActive(false);
                    }
                    break;
                case MenuState.Game:
                    SoundManager.Instance.StopMenuBGM();
                    GameManager.Instance.StartLevel(this.CurrentLevelMode.Mode);
                    break;
                default:
                    break;
            }
        }
        extra += EnterTask;
        await this.TransitionThread(this.CurrentState + 1, _inExtra: extra, _delay :_delay);

        if(this.CurrentState == MenuState.Title)
            SoundManager.Instance.StartSFX("beatshojo_05");
    }

    public async Task Previous()
    {

        if (this.IsTransitioning)
            return;
        if (this.CurrentState == MenuState.Game || this.CurrentState == MenuState.Title)
            return;
        
        await this.TransitionThread(this.CurrentState - 1);
        
        if(this.CurrentState == MenuState.Title)
            SoundManager.Instance.StartSFX("beatshojo_05");
    }

    public async Task FromGameBackToCharacter()
    {

        if (this.IsTransitioning)
            return;
        if (this.CurrentState != MenuState.Game)
            return;

        foreach(var ready in this.ReadyObject)
        {
            ready.SetActive(false);
        }

        Action extra = null;
        extra += SoundManager.Instance.StartMenuBGM;
        await this.TransitionThread(MenuState.Characters, _outExtra: extra);
    }

    public async Task TransitionThread(MenuState _next, Action _inExtra = null, Action _outExtra = null, int _delay = 0)
    {

        this.CurrentState = _next;

        this.IsTransitioning = true;
        
        await Task.Delay(_delay);

        this.Animator.SetTrigger("Out");
        await this.WaitForAnimatorChangeComplete();

        _inExtra?.Invoke();
            
        await Task.Delay(this.GetCurrentAnimationTime());
        await Task.Yield();

        this.Animator.SetInteger("State", (int)this.CurrentState);
        this.Animator.SetTrigger("In");
        await this.WaitForAnimatorChangeComplete();

        _outExtra?.Invoke();

        await Task.Delay(this.GetCurrentAnimationTime());
        await Task.Yield();

        this.IsTransitioning = false;
    }

    private void SwitchLevelMode(int _id = -1)
    {

        if(_id != -1)
            this.CurrentLevelMode = this.Modes[_id];
        else if(this.CurrentLevelMode == null)
            this.CurrentLevelMode = this.Modes[0];
        else if(this.CurrentLevelMode.Mode == this.Modes[0].Mode)
            this.CurrentLevelMode = this.Modes[1];
        else
            this.CurrentLevelMode = this.Modes[0];
        
        this.LevelModeName.text = this.CurrentLevelMode.Mode.ToString();
        this.LevelModePreview.sprite = this.CurrentLevelMode.Preview;
    }

    public void ResetCharacterSelection()
    {
        for (int i = 0; i < PlayerManager.Instance.MaxPlayer; i++)
        {
            this.ReadyObject[i].SetActive(false);
            this.SetCharacter(i, 0);
        }
    }

    public void SetCharacter(int _id, int _character = -1)
    {

        int character = _character;
        if (character == -1)
            character = this.CharacterID[_id] + 1;

        PlayerCharacter data = PlayerManager.Instance.PlayerChangeCharacter(_id, character);
        this.CharacterID[_id] = character;
        this.CharacterNames[_id].text = data.Name;
        // this.CharacterInfos[_id].text = data.Info;
        this.CharacterTypeTexts[_id].text = data.Type;
        this.CharacterEaseOfUseTexts[_id].text = data.EaseOfUse;
        this.CharacterIcons[_id].sprite = data.Character;
        // for (int i = 0; i < this.CharacterSpeed[_id].childCount; i++)
        // {
        //     this.CharacterSpeed[_id].GetChild(i).gameObject.SetActive(i < data.UISpeed);
        // }
        // for (int i = 0; i < this.CharacterRange[_id].childCount; i++)
        // {
        //     this.CharacterRange[_id].GetChild(i).gameObject.SetActive(i < data.UIRange);
        // }
    }
    
    public int GetCurrentAnimationTime() => (int)(this.Animator.GetCurrentAnimatorStateInfo(0).length * 1000);

    public async Task WaitForAnimatorChangeComplete()
    {
        
        int previous = this.Animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
        while(previous == this.Animator.GetCurrentAnimatorStateInfo(0).shortNameHash)
            await Task.Yield();
    }
    #region Singleton

    private static MenuManager _instance;
    public static MenuManager Instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<MenuManager>();
            }
            return _instance;
        }
    }

    #endregion
}

public enum MenuState
{
    Title,
    Levels,
    Characters,
    Game,
}

public enum Mode
{
    PRACTICE,
    PUSHING,
}

[Serializable]
public class LevelMode
{
    public Mode Mode;
    public Sprite Preview;
}