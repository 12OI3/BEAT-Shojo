using UnityEngine;

public class RuntimeHUD : MonoBehaviour
{
    public DualMicLoudness dual;
    public SpeechRecognition speech;

    public Vector2 referenceResolution = new Vector2(1920, 1080);
    public float margin = 16f;
    public float lineHeight = 44f;
    public int baseFontSize = 24;

    void Start()
    {
        // Auto-find components if not assigned
        if (dual == null)
            dual = FindObjectOfType<DualMicLoudness>();
        if (speech == null)
            speech = FindObjectOfType<SpeechRecognition>();
    }

    void OnGUI()
    {
        float sx = Screen.width / referenceResolution.x;
        float sy = Screen.height / referenceResolution.y;
        float scale = Mathf.Min(sx, sy);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

        GUI.skin.label.fontSize = Mathf.RoundToInt(baseFontSize);

        float x = margin;
        float y = margin;
        float w = referenceResolution.x - margin * 2f;
        float h = lineHeight;

        if (!dual)
        {
            GUI.Label(new Rect(x, y, w, h), "DualMicLoudness: <not assigned>");
            return;
        }

        // Microphone status
        GUI.Label(new Rect(x, y, w, h), $"Microphone Ready: {dual.Ready}");
        y += lineHeight;

        GUI.Label(new Rect(x, y, w, h), $"P1 Volume: {dual.LoudnessP1:F2}    P2 Volume: {dual.LoudnessP2:F2}");
        y += lineHeight;

        if (speech)
        {
            // Voice recognition status
            GUI.Label(new Rect(x, y, w, h), $"Voice Recognition: {speech.currentStatus}");
            y += lineHeight;

            // Performance information
            GUI.Label(new Rect(x, y, w, h), $"Last Command Latency: {speech.totalLatency:F1}ms");
            y += lineHeight;

            // Available commands
            GUI.Label(new Rect(x, y, w, h), "Voice Commands: attack p1, attack p2, defend, jump, special, power, combo, ultimate, dash");
            y += lineHeight;

            // Controls hint
            GUI.Label(new Rect(x, y, w, h), "Press R to restart voice recognition");
        }
        else
        {
            GUI.Label(new Rect(x, y, w, h), "Speech Recognition: <not assigned>");
        }
    }
}