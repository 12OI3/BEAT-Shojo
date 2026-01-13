using System.Threading.Tasks;
using UnityEngine;

public class Dash : PlayerState
{

    private bool IsCoolDown;
    private float Timer;
    private float ITimer;
    private Vector2 Direction;

    public override void OnEnter(Player _player)
    {
        base.OnEnter(_player);

        this.IsCoolDown = false;
        this.Timer = this.Player.CharacterData.DashTime;
        this.ITimer = this.Player.CharacterData.DashITime;
        this.Player.ToggleInvincible(true);
        if(this.Player.MoveInput.x != 0)
            this.Player.UpdateDirection(this.Player.MoveInput.x > 0 ? 1 : -1);
        this.Direction = (this.Player.IsRight ? Vector2.right : Vector2.left) * this.Player.CharacterData.DashForce;
        // this.Player.Rigidbody.linearVelocity = this.Direction;
        this.Player.Rigidbody.linearVelocity = Vector3.zero;

        this.Player.Animator.SetTrigger(this.Player.CheckGround() ? "Dash" : "AirDash");
        SoundManager.Instance.StartSFX("dash2");
        EffectManager.Instance.RunEffect(_player, this.Player.IsRight);
        EffectManager.Instance.DashEffect(this.Player);
    }

    public override void OnExit()
    {

    }

    public override void UpdateState()
    {

        if (this.Timer > 0)
        {
            this.Timer -= Time.timeScale;
            this.Player.Rigidbody.transform.position += new Vector3(this.Direction.x, this.Direction.y) * Time.deltaTime;
        }
        if (this.Timer <= 0 && !this.IsCoolDown)
        {
            _ = this.DashCoolDown(this.Player.IsInvincible == -1);
            this.Timer = 0;
        }
        
        if (this.ITimer > 0)
            this.ITimer -= Time.timeScale;
        if (this.ITimer <= 0)
        {
            this.Player.ToggleInvincible(false);
            this.ITimer = 0;
        }
    }
    
    private async Task DashCoolDown(bool _isCancel) 
    {

        this.IsCoolDown = true;
        bool air = !this.Player.CheckGround();
        this.Player.Rigidbody.linearVelocity = this.Direction * this.Player.CharacterData.DashRecoveryScaleDown;

        if(!this.Player.IsMoveInput)
            this.Player.UpdateDirection(this.Player.IsRight ? -1 : 1);

        float timer = this.Player.CharacterData.DashCooldown;
        while (timer >= 0 && this.Player.GetState().GetType() != typeof(Hurt))
        {

            if(_isCancel && (this.Player.SpecialChecker() || this.Player.JumpChecker()))
                return;
            if (this.Player.CheckGround())
            {
                timer -= Time.timeScale;
                if (air)
                    break;
            }
            else
            {
                Vector3 move = Vector3.zero;
                move += this.Player.MoveInput.x == 0 ? Vector3.right * this.Player.Rigidbody.linearVelocity.x : this.Player.GetHorizontalMovement(true);
                move += Vector3.up * (this.Player.Rigidbody.linearVelocity.y + this.Player.CharacterData.Gravity);
                this.Player.Rigidbody.linearVelocity = move;
            }
            await Task.Yield();
        }

        if(this.Player.GetState().GetType() != typeof(Hurt))
            this.Player.ChangeState(new Air());
        this.IsCoolDown = false;
    }
}