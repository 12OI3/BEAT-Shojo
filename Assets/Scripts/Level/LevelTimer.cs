using TMPro;
using UnityEngine;

public class LevelTimer : MonoBehaviour
{

    public string DangerCountingPrefix = "<color=##FF0000>";
    public TextMeshProUGUI Text;

    void Update()
    {

        float time = LevelManager.Instance.LevelTimer;
        string timeText = time.ToString("F0");
        if (time <= LevelManager.Instance.LevelIntense)
            timeText = this.DangerCountingPrefix + timeText;
        this.Text.text = timeText;
    }
}
