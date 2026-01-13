using UnityEngine;

public class Move : PlayerState
{

    public override void OnEnter(Player _player)
    {
        base.OnEnter(_player);

        this.Player.Animator.SetTrigger("Move");
        EffectManager.Instance.RunEffect(_player, this.Player.MoveInput.x > 0);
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
        if (this.Player.IdleChecker())
            return;
        if (this.Player.JumpChecker())
            return;
        if (this.Player.SpecialChecker())
            return;

        Vector3 move = Vector3.zero; 
        move += this.Player.GetHorizontalMovement();
        this.Player.Rigidbody.linearVelocity = move;

        this.Player.UpdateDirection();
    }
}