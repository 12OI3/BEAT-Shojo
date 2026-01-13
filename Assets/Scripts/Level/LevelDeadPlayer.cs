using UnityEngine;

public class LevelDeadPlayer : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D _col)
    {

        Player player = _col.gameObject.GetComponentInParent<Player>();
        if(player == null)
            return;
        EffectManager.Instance.CharacterDeadEffect(player.Rigidbody.transform, Quaternion.LookRotation(-player.Rigidbody.linearVelocity));
        player.ChangeState(new Dead());
    }
}
