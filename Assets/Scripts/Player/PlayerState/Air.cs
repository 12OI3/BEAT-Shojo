using UnityEngine;

public class Air : PlayerState
{

    public float RespawnInvincibleTimer;
    public bool IsRespawnInvincible;

    public Air(float _invincibleDropTime = 0f)
    {

        this.IsRespawnInvincible = _invincibleDropTime > 0f;
        this.RespawnInvincibleTimer = _invincibleDropTime;
    }

    public override void OnEnter(Player _player)
    {
        base.OnEnter(_player);

        this.Player.IsRespawnInvincible = this.IsRespawnInvincible;
        this.Player.Animator.SetTrigger("Fall");
    }

    public override void OnExit()
    {
        this.Player.IsRespawnInvincible = false;
    }

    public override void UpdateState()
    {

        if(this.RespawnInvincibleTimer > 0f)
        {
            this.RespawnInvincibleTimer -= Time.deltaTime;
            return;
        }

        if (this.Player.DashChecker())
            return;
        if (this.Player.CheckGround())
        {
            this.Player.ChangeState(new Idle());
            return;
        }
        if (this.Player.SpecialChecker())
            return;
        
        Vector3 move = Vector3.zero; 
        move += this.Player.MoveInput.x == 0 ? Vector3.right * this.Player.Rigidbody.linearVelocity.x :  this.Player.GetHorizontalMovement(true);
        move +=
            Vector3.up * (this.Player.Rigidbody.linearVelocity.y +
            this.Player.CharacterData.Gravity +
            (this.Player.MoveInput.y < 0 ? this.Player.CharacterData.Gravity * this.Player.CharacterData.FallScale : 0f));
        this.Player.Rigidbody.linearVelocity = move;

        this.Player.UpdateDirection();
    }
}