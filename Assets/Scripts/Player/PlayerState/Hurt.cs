using Unity.VisualScripting;
using UnityEngine;

public class Hurt : PlayerState
{

    private Vector2 Direction;

    public Hurt( Vector2 _direction)
    {
        this.Direction = _direction;
    }

    public override void OnEnter(Player _player)
    {
        base.OnEnter(_player);

        this.Player.IsHurt = LevelManager.Instance.HitStun;
        this.Player.Rigidbody.linearVelocity = this.Direction * LevelManager.Instance.FlyPower;
        this.Player.UpdateDirection(this.Direction.x > 0 ? -1 : 1);
        this.Player.ToggleHurting(true);
        this.Player.SpriteRenderer.sprite = this.Player.SpriteRenderer.sprite;
        
        this.Player.Animator.SetInteger("OnHit", 2);
    }

    public override void OnExit()
    {

        this.Player.ToggleHurting(false);
        this.Player.Animator.SetInteger("OnHit", 0);
    }

    public override void UpdateState()
    {
        
        // if (!this.Player.CheckGround())
        // {
        //     Vector3 move = this.Player.Rigidbody.linearVelocity;
        //     move += Vector3.up * this.Player.CharacterData.Gravity;
        //     this.Player.Rigidbody.linearVelocity = move;
        // }

        Debug.Log(this.Player.Rigidbody.linearVelocity.magnitude);
        this.Player.IsHurt -= Time.timeScale;
        if(this.Player.IsHurt <= 0f)
        {
            this.Player.ChangeState(new Dead());
        }
    }
}