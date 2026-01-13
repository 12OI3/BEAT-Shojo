using UnityEngine;

public class Dead : PlayerState
{

    public override void OnEnter(Player _player)
    {
        base.OnEnter(_player);

        this.Player.Animator.SetTrigger("Dead");
        Rigidbody2D rb = this.Player.Rigidbody;
        rb.transform.position = rb.transform.position * 1000;
        CameraManager.Instance.RemoveCinemachineTargetGroup(rb.transform);
        CameraManager.Instance.ChangeFullViewAnchorToDefaultWeight(true);
        _ = LevelManager.Instance.PlayerKill(_player.PlayerID);
    }

    public override void OnExit()   
    {

        CameraManager.Instance.ChangeFullViewAnchorToDefaultWeight(false);
    }

    public override void UpdateState()
    {

    }
}