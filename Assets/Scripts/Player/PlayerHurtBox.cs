using UnityEngine;

public class PlayerHurtBox : MonoBehaviour
{

    public Skill Skill;
    public HurtBoxData HurtBox;
    public int MasterID;
    public bool IsRight;

    public void Init(Skill _skill, HurtBoxData _box, int _id, bool _isRight)
    {
        this.Skill = _skill;
        this.HurtBox = _box;
        this.MasterID = _id;
        this.IsRight = _isRight;
    }

    private void OnTriggerEnter2D(Collider2D _col)
    {

        if (this.Skill == null)
            return;
        if (LevelManager.Instance != null & LevelManager.Instance.AttackProhibit)
            return;

        GameObject target = _col.gameObject;
        if (target.tag != "HitBox")
            return;
        Player player = target.GetComponentInParent<Player>();
        if (player == null)
            return;

        if (player.PlayerID == this.MasterID)
            return;
        if (this.Skill.IsHit.Contains(player.PlayerID))
            return;
        this.Skill.IsHit.Add(player.PlayerID);

        if (player.IsInvincible == 1)
        {
            player.IsInvincible = -1;
            EffectManager.Instance.DashStop(player);
            return;
        }
        else if (player.IsInvincible == -1)
        {
            return;
        }
        if (player.IsRespawnInvincible)
        {
            return;
        }

        if (this.HurtBox.Direction == Vector2.zero)
            this.HurtBox.Direction = _col.gameObject.transform.position - this.transform.position;
        this.HurtBox.Direction.Normalize();
        player.SetHurt(this.IsRight ? this.HurtBox.Direction : new Vector2(-this.HurtBox.Direction.x, this.HurtBox.Direction.y));
        EffectManager.Instance.HitStop(player.SpriteRenderer.transform);
    }
}
