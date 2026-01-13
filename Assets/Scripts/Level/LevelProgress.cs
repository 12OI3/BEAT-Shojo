using UnityEngine;
using UnityEngine.UI;

public class LevelProgress : MonoBehaviour
{

    public float ProgressWidth = 1600f;
    public RectTransform Player1;
    public RectTransform Player2;
    public Image Player1Icon;
    public Image Player2Icon;
    public float MoveSpeed;

    void Update()
    {

        float result = LevelManager.Instance.LevelResult;
        float diff = LevelManager.Instance.LevelDiff;
        float left = result;
        float right = result;
        if (diff < result)
            left = diff;
        else if (diff > result)
            right = diff;

        // Left
        float target = left * this.ProgressWidth / 2;
        float changed = target;
        if (this.Player1.anchoredPosition.x > target)
        {
            if (this.Player1.anchoredPosition.x - this.MoveSpeed * Time.deltaTime < target)
                changed = target;
            else
                changed = this.Player1.anchoredPosition.x - this.MoveSpeed * Time.deltaTime;
        }
        else if (this.Player1.anchoredPosition.x < target)
        {
            if (this.Player1.anchoredPosition.x + this.MoveSpeed * Time.deltaTime > target)
                changed = target;
            else
                changed = this.Player1.anchoredPosition.x + this.MoveSpeed * Time.deltaTime;
        }
        this.Player1.anchoredPosition = new Vector2(changed, this.Player1.anchoredPosition.y);

        // Right
        target = right * this.ProgressWidth / 2;
        changed = target;
        if (this.Player2.anchoredPosition.x > target)
        {
            if (this.Player2.anchoredPosition.x - this.MoveSpeed * Time.deltaTime < target)
                changed = target;
            else
                changed = this.Player2.anchoredPosition.x - this.MoveSpeed * Time.deltaTime;
        }
        else if (this.Player2.anchoredPosition.x < target)
        {
            if (this.Player2.anchoredPosition.x + this.MoveSpeed * Time.deltaTime > target)
                changed = target;
            else
                changed = this.Player2.anchoredPosition.x + this.MoveSpeed * Time.deltaTime;
        }
        this.Player2.anchoredPosition = new Vector2(changed, this.Player2.anchoredPosition.y);

        // update picture
        this.Player1Icon.sprite = PlayerManager.Instance.Players[0].CharacterData.CharacterUI;
        this.Player2Icon.sprite = PlayerManager.Instance.Players[1].CharacterData.CharacterUI;
        this.Player1Icon.color = new Color(this.Player1Icon.color.r, this.Player1Icon.color.g, this.Player1Icon.color.b, result - diff > 0f ? 0.7f : 1f);
        this.Player2Icon.color = new Color(this.Player2Icon.color.r, this.Player2Icon.color.g, this.Player2Icon.color.b, result - diff < 0f ? 0.7f : 1f);
    }
}
