using UnityEngine;

public class Jump : PlayerState
{

    public float InitJumpTimer;

    public override void OnEnter(Player _player)
    {
        base.OnEnter(_player);

        this.Player.IsGrounded = -this.Player.IsGrounded;
        this.InitJumpTimer = this.Player.CharacterData.InitJumpForceTime;

        EffectManager.Instance.JumpEffect(this.Player);
        SoundManager.Instance.StartSFX("jump");
        this.Player.Animator.SetTrigger("Jump");
    }

    public override void OnExit()
    {

        this.Player.IsGrounded = 0;
    }

    public override void UpdateState()
    {
        
        if (this.Player.DashChecker())
            return;
        if (this.Player.AirChecker())
            return;
        if (this.Player.SpecialChecker())
            return;
        
        Vector3 move = Vector3.zero; 
        move += this.Player.GetHorizontalMovement(true);
        move += Vector3.up * this.Player.CharacterData.JumpForce * (this.InitJumpTimer >= 0 ? this.Player.CharacterData.InitJumpForceScale : 1f);
        this.Player.Rigidbody.linearVelocity = move;

        this.Player.IsGrounded ++;
        this.InitJumpTimer -= Time.timeScale;

        this.Player.UpdateDirection();
    }
}