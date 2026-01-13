using UnityEngine;

public class Idle : PlayerState
{

    public override void OnEnter(Player _player)
    {
        base.OnEnter(_player);

        this.Player.Animator.SetTrigger("Idle");
        this.Player.IsGrounded = this.Player.CharacterData.JumpTime;
    }

    public override void OnExit()
    {

    }

    public override void UpdateState()
    {

        if (!this.Player.CheckGround())
            this.Player.ChangeState(new Air());
        if (this.Player.DashChecker())
            return;
        if (this.Player.MoveChecker())
            return;
        if (this.Player.JumpChecker())
            return;
        if (this.Player.SpecialChecker())
            return;
            
        Vector3 move = Vector3.zero;
        this.Player.Rigidbody.linearVelocity = move;
    }
}