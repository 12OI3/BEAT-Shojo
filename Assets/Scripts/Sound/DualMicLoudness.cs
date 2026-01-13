using UnityEngine;
using System.Collections;

public class DualMicLoudness : MonoBehaviour
{
    [Header("Microphone Devices")]
    public string deviceP1 = "";
    public string deviceP2 = "";

    [Header("Audio Settings")]
    public int sampleRate = 48000;
    public int clipLengthSec = 1;
    public bool muteMonitor = true;

    [Header("Volume Settings")]
    public float noiseFloorDb = -60f;
    public float maxDb = 0f;
    public float smoothTime = 0.08f;
    public int windowSize = 2048;

    [Header("Status")]
    [SerializeField] private float loudnessP1 = -1f;
    [SerializeField] private float loudnessP2 = -1f;
    [SerializeField] private bool isReady = false;

    private AudioSource audioSourceP1, audioSourceP2;
    private AudioClip clipP1, clipP2;
    private float[] bufferP1, bufferP2;
    private float smoothedP1 = 0f, smoothedP2 = 0f;

    // Public properties for external access
    public bool Ready => isReady;
    public float LoudnessP1 => loudnessP1;
    public float LoudnessP2 => loudnessP2;
    public string CurrentDevice => $"{deviceP1} | {deviceP2}";

    void Start()
    {
        // Create independent AudioSource components
        audioSourceP1 = gameObject.AddComponent<AudioSource>();
        audioSourceP2 = gameObject.AddComponent<AudioSource>();

        foreach (var source in new[] { audioSourceP1, audioSourceP2 })
        {
            source.loop = true;
            source.playOnAwake = false;
            source.mute = muteMonitor;
        }

        // Print available devices
        PrintAvailableDevices();

        StartMicrophones();
    }

    private void PrintAvailableDevices()
    {
        string[] devices = Microphone.devices;
        Debug.Log("=== Available Microphone Devices ===");
        for (int i = 0; i < devices.Length; i++)
        {
            Debug.Log($"{i}: {devices[i]}");
        }
    }

    public void StartMicrophones()
    {
        StopMicrophones();

        // Check device availability
        string[] devices = Microphone.devices;

        // Auto-assign devices if not specified
        if (string.IsNullOrEmpty(deviceP1) && devices.Length > 0)
            deviceP1 = devices[0];
        if (string.IsNullOrEmpty(deviceP2) && devices.Length > 1)
            deviceP2 = devices[1];
        else if (string.IsNullOrEmpty(deviceP2) && devices.Length == 1)
            deviceP2 = devices[0];

        Debug.Log($"Starting Microphones: P1={deviceP1}, P2={deviceP2}");

        // Start both microphones simultaneously
        clipP1 = Microphone.Start(deviceP1, true, clipLengthSec, sampleRate);
        clipP2 = Microphone.Start(deviceP2, true, clipLengthSec, sampleRate);

        if (clipP1 != null && clipP2 != null)
        {
            StartCoroutine(WaitForMicrophonesReady());
        }
        else
        {
            Debug.LogError("Failed to start microphones");
        }
    }

    private IEnumerator WaitForMicrophonesReady()
    {
        while (Microphone.GetPosition(deviceP1) <= 0 || Microphone.GetPosition(deviceP2) <= 0)
            yield return null;

        audioSourceP1.clip = clipP1;
        audioSourceP2.clip = clipP2;

        audioSourceP1.Play();
        audioSourceP2.Play();

        bufferP1 = new float[windowSize];
        bufferP2 = new float[windowSize];

        smoothedP1 = smoothedP2 = 0f;
        isReady = true;

        Debug.Log("Dual Microphone System Ready!");
    }

    void Update()
    {
        if (!isReady) return;

        if (!Microphone.IsRecording(deviceP1) || !Microphone.IsRecording(deviceP2))
        {
            isReady = false;
            return;
        }

        // Calculate loudness for both microphones
        loudnessP1 = CalculateLoudness(clipP1, deviceP1, ref bufferP1, ref smoothedP1);
        loudnessP2 = CalculateLoudness(clipP2, deviceP2, ref bufferP2, ref smoothedP2);
    }

    private float CalculateLoudness(AudioClip clip, string device, ref float[] buffer, ref float smoothedValue)
    {
        int currentPos = Microphone.GetPosition(device);
        if (currentPos <= 0 || clip.samples == 0) return -1f;

        int samplesToRead = Mathf.Min(windowSize, clip.samples);
        if (buffer == null || buffer.Length != samplesToRead)
            buffer = new float[samplesToRead];

        int start = currentPos - samplesToRead;
        if (start < 0) start += clip.samples;

        if (start + samplesToRead <= clip.samples)
        {
            clip.GetData(buffer, start);
        }
        else
        {
            int firstPart = clip.samples - start;
            int secondPart = samplesToRead - firstPart;

            var temp1 = new float[firstPart];
            var temp2 = new float[secondPart];

            clip.GetData(temp1, start);
            clip.GetData(temp2, 0);

            System.Array.Copy(temp1, 0, buffer, 0, firstPart);
            System.Array.Copy(temp2, 0, buffer, firstPart, secondPart);
        }

        // Calculate RMS
        float sum = 0f;
        for (int i = 0; i < samplesToRead; i++)
        {
            sum += buffer[i] * buffer[i];
        }
        float rms = Mathf.Sqrt(sum / samplesToRead);

        // Convert to dB and normalize
        float db = (rms > 1e-7f) ? 20f * Mathf.Log10(rms) : noiseFloorDb - 20f;
        float normalized = Mathf.InverseLerp(noiseFloorDb, maxDb, db);

        // Apply smoothing
        if (smoothTime > 0f)
        {
            float alpha = Time.deltaTime / Mathf.Max(0.001f, smoothTime);
            smoothedValue = Mathf.Lerp(smoothedValue, normalized, alpha);
            return smoothedValue;
        }

        return normalized;
    }

    public void StopMicrophones()
    {
        if (!string.IsNullOrEmpty(deviceP1) && Microphone.IsRecording(deviceP1))
            Microphone.End(deviceP1);
        if (!string.IsNullOrEmpty(deviceP2) && Microphone.IsRecording(deviceP2))
            Microphone.End(deviceP2);

        if (audioSourceP1 && audioSourceP1.isPlaying) audioSourceP1.Stop();
        if (audioSourceP2 && audioSourceP2.isPlaying) audioSourceP2.Stop();

        clipP1 = clipP2 = null;
        isReady = false;
    }

    void OnDisable() => StopMicrophones();
    void OnDestroy() => StopMicrophones();
}