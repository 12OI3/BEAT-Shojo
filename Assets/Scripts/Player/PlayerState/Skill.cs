using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class Skill : PlayerState
{

    public List<int> IsHit;
    public bool IsDone;
    public PlayerSkill Data;
    public SkillType Type;

    public Skill(SkillType _type)
    {
        this.Type = _type;
    }

    public override void OnEnter(Player _player)
    {
        base.OnEnter(_player);

        this.Player.Animator.SetTrigger(this.Type.ToString());
        switch (this.Type)
        {
            case SkillType.Special:
                _ = this.HurtBoxFlow(this.Player.CharacterData.SpecialAttack);
                break;
            case SkillType.ForwardSpecial:
                _ = this.HurtBoxFlow(this.Player.CharacterData.ForwardSpecialAttack);
                break;
            case SkillType.AirSpecial:
                _ = this.HurtBoxFlow(this.Player.CharacterData.AirSpecialAttack);
                break;
            default:
                break;
        }
    }

    public override void OnExit()
    {

    }

    public override void UpdateState()
    {

        if (this.IsDone)
        {

            this.Player.ChangeState(new Air());
            return;
        }

        if (this.Type == SkillType.AirSpecial)
        {

            Vector3 move = Vector3.zero; 
            move += this.Player.MoveInput.x == 0 ? Vector3.right * this.Player.Rigidbody.linearVelocity.x :  this.Player.GetHorizontalMovement(true);
            move +=
                Vector3.up * (this.Player.Rigidbody.linearVelocity.y +
                this.Player.CharacterData.Gravity +
                (this.Player.MoveInput.y < 0 ? this.Player.CharacterData.Gravity * this.Player.CharacterData.FallScale : 0f));
            this.Player.Rigidbody.linearVelocity = move;

            if (this.Player.CheckGround())
            {
                
                this.IsDone = true;
                this.Player.ChangeState(new Idle());
                return;
            }
        }
    }

    public async Task HurtBoxFlow(PlayerSkill _skill)
    {

        float timer = 0;

        this.Data = _skill;

        this.IsDone = false;
        this.IsHit = new();
        if (this.Player.MoveInput.x != 0)
            this.Player.UpdateDirection(this.Player.MoveInput.x > 0 ? 1 : -1);


        List<GameObject> boxes = this.Player.GenerateHurtBox(this);
        bool CancelCheck()
        {
            
            if (this.IsDone || this.Player.GetState().GetType() == typeof(Hurt))
            {
                this.Player.DestroyHurtBox(boxes);
            }
            return this.IsDone;
        }

        this.SetVelocity(_skill.StartRigidbodyVelocity);
        
        timer = _skill.StartUp;
        while(timer >= 0)
        {
            timer -= Time.timeScale;
            if (CancelCheck())
                break;
            await Task.Yield();
        }
        if (CancelCheck())
            return;

        this.Player.EnableHurtBox(boxes);

        this.SetVelocity(_skill.ActiveRigidbodyVelocity);

        SoundManager.Instance.StartSFX(_skill.SFX == "" ? "SHOW2" : _skill.SFX);
        
        timer = _skill.Active;
        while(timer >= 0)
        {
            timer -= Time.timeScale;
            if (CancelCheck())
                break;
            await Task.Yield();
        }
        if (CancelCheck())
            return;

        this.Player.DisableHurtBox(boxes);

        this.SetVelocity(_skill.RecoveryRigidbodyVelocity);

        timer = _skill.Recovery;
        while(timer >= 0)
        {

            timer  -= Time.timeScale;
            if (CancelCheck())
                break;
            await Task.Yield();
        }
        if (CancelCheck())
            return;

        this.Player.DestroyHurtBox(boxes);

        this.IsDone = true;
    }

    private void SetVelocity(Vector2 _velocity)
    {

        this.Player.Rigidbody.linearVelocity = new Vector3(
                _velocity.x * (this.Player.IsRight ? 1f : -1f),
                this.Player.Rigidbody.linearVelocity.y + _velocity.y * -this.Player.CharacterData.Gravity);
    }
}

public enum SkillType
{
    Special,
    ForwardSpecial,
    AirSpecial,
}