using UnityEngine;

public class LevelBouncePlayer : MonoBehaviour
{

    public Vector2 FacingDireciton;

    void OnCollisionEnter2D(Collision2D _other)
    {

        if (!this.enabled)
            return;

        Player player = _other.gameObject.GetComponentInParent<Player>();
        if(player == null)
            return;
        if (player.GetState().GetType() != typeof(Hurt))
            return;

        Vector2 dir = FacingDireciton.normalized;
        float dot = Vector2.Dot(_other.relativeVelocity, dir);
        Vector2 move = _other.relativeVelocity - 2f * dot * dir;

        player.Rigidbody.linearVelocity = move.normalized * LevelManager.Instance.FlyPower;

        EffectManager.Instance.WallStop(player.Rigidbody.transform, Quaternion.LookRotation(this.FacingDireciton));
    }
}
