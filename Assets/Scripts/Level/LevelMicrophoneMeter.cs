using UnityEngine;
using UnityEngine.UI;

public class LevelMicrophoneMeter : MonoBehaviour
{

    public int PlayerID;
    public Vector2 Original;
    public RectTransform Rect;
    public Image MeterIcon;
    public Color Success;
    public Color Fail;

    void Start()
    {
        this.Original = this.Rect.sizeDelta;
    }

    void Update()
    {
        this.Rect.sizeDelta = new Vector2(this.Original.x, this.Original.y * MicrophoneManager.Instance.GetLoudnessFromMic(this.PlayerID));
        this.MeterIcon.color = MicrophoneManager.Instance.GetLoudnessInput(this.PlayerID) ? this.Success : this.Fail;
    }
}
