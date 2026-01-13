using UnityEngine;
using UnityEngine.UI;

public class VoiceMeeterTest : MonoBehaviour
{
    [Header("UI References")]
    public Text statusText;
    public Text volumeTextP1;
    public Text volumeTextP2;
    public Image indicatorP1;
    public Image indicatorP2;

    private DualMicLoudness voiceMeeterInput;

    void Start()
    {
        voiceMeeterInput = FindObjectOfType<DualMicLoudness>();
    }

    void Update()
    {
        if (voiceMeeterInput != null && voiceMeeterInput.Ready)
        {
            // 更新UI
            volumeTextP1.text = $"P1: {voiceMeeterInput.LoudnessP1:F2}";
            volumeTextP2.text = $"P2: {voiceMeeterInput.LoudnessP2:F2}";

            // 视觉指示器
            indicatorP1.color = Color.Lerp(Color.green, Color.red, voiceMeeterInput.LoudnessP1);
            indicatorP2.color = Color.Lerp(Color.green, Color.red, voiceMeeterInput.LoudnessP2);

            statusText.text = "VoiceMeeter 已连接";
            statusText.color = Color.green;
        }
        else
        {
            statusText.text = "VoiceMeeter 未连接";
            statusText.color = Color.red;
        }
    }

    //public void RestartCapture()
    //{
    //    if (voiceMeeterInput != null)
    //    {
    //        voiceMeeterInput.StartVoiceMeeterCapture();
    //    }
    //}
}