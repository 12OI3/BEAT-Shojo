using UnityEngine;

public class PlayerInvincibleDropEffect : MonoBehaviour
{

    public Player Player;

    public float Timer;
    public float ChangingSign = 1f;
    public float ChangingTime = 0.15f;
    public float MinAlpha = 0f;
    public float MaxAlpha = 0.5f;

    void Start()
    {

        this.Player = this.GetComponentInParent<Player>();
        this.Timer = 0f;
    }
    
    void LateUpdate()
    {

        if (!this.Player.IsRespawnInvincible)
        {
            this.Timer = 0f;
            return;
        }

        if (this.ChangingSign == 1f && this.Timer >= this.ChangingTime)
        {
            this.Timer = this.ChangingTime;
            this.ChangingSign = -1f;
        }
        else if (this.ChangingSign == -1f && this.Timer <= 0f)
        {
            this.Timer = 0f;
            this.ChangingSign = 1f;
        }
        
        this.Timer += this.ChangingSign * Time.deltaTime;
        this.Player.SpriteRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(this.MinAlpha, this.MaxAlpha, this.Timer / this.ChangingTime));
    }
}
