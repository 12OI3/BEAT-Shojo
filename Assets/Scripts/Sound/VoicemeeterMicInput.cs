using UnityEngine;
using System.Collections;

public class VoicemeeterMicInput : MonoBehaviour
{
    [Header("VoiceMeeter Device Configuration")]
    [Tooltip("Device for Player 1 (e.g., Stereo Input 1)")]
    public string deviceP1 = "Voicemeeter Output";

    [Tooltip("Device for Player 2 (e.g., Stereo Input 2)")]
    public string deviceP2 = "Voicemeeter Aux Output";

    [Header("Audio Settings")]
    public int sampleRate = 44100;
    public int clipLengthSec = 1;
    public bool autoStart = true;
    public bool muteOutput = true;

    [Header("Loudness Settings")]
    public float noiseFloorDb = -60f;
    public float maxDb = 0f;
    public float smoothTime = 0.1f;
    public int analysisWindow = 1024;

    [Header("Runtime Info")]
    [SerializeField] private string currentDeviceP1;
    [SerializeField] private string currentDeviceP2;
    [SerializeField] private bool isReady = false;
    [SerializeField] private float loudnessP1 = -1f;
    [SerializeField] private float loudnessP2 = -1f;

    private AudioSource audioSourceP1, audioSourceP2;
    private AudioClip clipP1, clipP2;
    private float[] bufferP1, bufferP2;
    private float smoothedP1 = 0f, smoothedP2 = 0f;

    // Public accessors
    public bool Ready => isReady;
    public float LoudnessP1 => loudnessP1;
    public float LoudnessP2 => loudnessP2;
    public string DeviceNameP1 => currentDeviceP1;
    public string DeviceNameP2 => currentDeviceP2;

    public System.Action OnDevicesReady;
    public System.Action<string> OnDeviceError;

    void Start()
    {
        // Print available devices for debugging
        //VoiceMeeterDeviceManager.PrintAvailableDevices();

        // Create audio sources
        audioSourceP1 = gameObject.AddComponent<AudioSource>();
        audioSourceP2 = gameObject.AddComponent<AudioSource>();

        foreach (var source in new[] { audioSourceP1, audioSourceP2 })
        {
            source.loop = true;
            source.playOnAwake = false;
            source.mute = muteOutput;
        }

        if (autoStart)
        {
            StartMicrophones();
        }
    }

    public void StartMicrophones()
    {
        StopMicrophones();

        // Resolve device names
        currentDeviceP1 = ResolveDeviceName(deviceP1, "VoiceMeeter Output");
        currentDeviceP2 = ResolveDeviceName(deviceP2, "VoiceMeeter Aux Output");

        if (string.IsNullOrEmpty(currentDeviceP1) || string.IsNullOrEmpty(currentDeviceP2))
        {
            Debug.LogError("Failed to resolve VoiceMeeter devices!");
            OnDeviceError?.Invoke("Device resolution failed");
            return;
        }

        Debug.Log($"Starting VoiceMeeter microphones:\nP1: {currentDeviceP1}\nP2: {currentDeviceP2}");

        // Start both microphones
        clipP1 = Microphone.Start(currentDeviceP1, true, clipLengthSec, sampleRate);
        clipP2 = Microphone.Start(currentDeviceP2, true, clipLengthSec, sampleRate);

        if (clipP1 == null || clipP2 == null)
        {
            Debug.LogError("Failed to start one or both microphones");
            OnDeviceError?.Invoke("Microphone startup failed");
            return;
        }

        StartCoroutine(WaitForMicrophonesReady());
    }

    private string ResolveDeviceName(string preferredName, string fallbackPattern)
    {
        // If preferred name is specified and exists, use it
        if (!string.IsNullOrEmpty(preferredName))
        {
            string exactMatch = VoiceMeeterDeviceManager.FindDeviceByName(preferredName);
            if (!string.IsNullOrEmpty(exactMatch))
                return exactMatch;
        }

        // Otherwise, try to find by pattern
        var voiceMeeterDevices = VoiceMeeterDeviceManager.GetVoiceMeeterDevices();
        if (voiceMeeterDevices.Count >= 2)
        {
            if (preferredName.ToLower().Contains("aux") || fallbackPattern.Contains("Aux"))
                return voiceMeeterDevices.Count > 1 ? voiceMeeterDevices[1] : voiceMeeterDevices[0];
            else
                return voiceMeeterDevices[0];
        }

        return null;
    }

    private IEnumerator WaitForMicrophonesReady()
    {
        // Wait until both microphones start producing samples
        while (Microphone.GetPosition(currentDeviceP1) <= 0 || Microphone.GetPosition(currentDeviceP2) <= 0)
            yield return null;

        // Set up audio sources
        audioSourceP1.clip = clipP1;
        audioSourceP2.clip = clipP2;

        audioSourceP1.Play();
        audioSourceP2.Play();

        // Initialize analysis buffers
        bufferP1 = new float[analysisWindow];
        bufferP2 = new float[analysisWindow];

        smoothedP1 = smoothedP2 = 0f;
        isReady = true;

        Debug.Log("VoiceMeeter microphones ready!");
        OnDevicesReady?.Invoke();
    }

    void Update()
    {
        if (!isReady) return;

        // Check if microphones are still recording
        if (!Microphone.IsRecording(currentDeviceP1) || !Microphone.IsRecording(currentDeviceP2))
        {
            Debug.LogWarning("Microphone recording stopped unexpectedly");
            isReady = false;
            return;
        }

        // Update loudness for both channels
        loudnessP1 = CalculateLoudness(clipP1, currentDeviceP1, ref bufferP1, ref smoothedP1);
        loudnessP2 = CalculateLoudness(clipP2, currentDeviceP2, ref bufferP2, ref smoothedP2);
    }

    private float CalculateLoudness(AudioClip clip, string device, ref float[] buffer, ref float smoothedValue)
    {
        int currentPos = Microphone.GetPosition(device);
        if (currentPos <= 0 || clip.samples == 0) return -1f;

        int samplesToRead = Mathf.Min(analysisWindow, clip.samples);
        if (buffer == null || buffer.Length != samplesToRead)
            buffer = new float[samplesToRead];

        // Calculate start position (reading the most recent samples)
        int start = currentPos - samplesToRead;
        if (start < 0) start += clip.samples;

        // Read audio data with wrap-around handling
        if (start + samplesToRead <= clip.samples)
        {
            clip.GetData(buffer, start);
        }
        else
        {
            int firstPart = clip.samples - start;
            int secondPart = samplesToRead - firstPart;

            var tempBuffer1 = new float[firstPart];
            var tempBuffer2 = new float[secondPart];

            clip.GetData(tempBuffer1, start);
            clip.GetData(tempBuffer2, 0);

            System.Array.Copy(tempBuffer1, 0, buffer, 0, firstPart);
            System.Array.Copy(tempBuffer2, 0, buffer, firstPart, secondPart);
        }

        // Calculate RMS
        float sum = 0f;
        for (int i = 0; i < samplesToRead; i++)
        {
            sum += buffer[i] * buffer[i];
        }
        float rms = Mathf.Sqrt(sum / samplesToRead);

        // Convert to dB and normalize to 0-1 range
        float db = (rms > 1e-7f) ? 20f * Mathf.Log10(rms) : noiseFloorDb - 20f;
        float normalized = Mathf.InverseLerp(noiseFloorDb, maxDb, db);

        // Apply smoothing
        if (smoothTime > 0f)
        {
            float alpha = 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.001f, smoothTime));
            smoothedValue = Mathf.Lerp(smoothedValue, normalized, alpha);
            return smoothedValue;
        }

        smoothedValue = normalized;
        return normalized;
    }

    public void StopMicrophones()
    {
        if (!string.IsNullOrEmpty(currentDeviceP1) && Microphone.IsRecording(currentDeviceP1))
            Microphone.End(currentDeviceP1);
        if (!string.IsNullOrEmpty(currentDeviceP2) && Microphone.IsRecording(currentDeviceP2))
            Microphone.End(currentDeviceP2);

        if (audioSourceP1 && audioSourceP1.isPlaying) audioSourceP1.Stop();
        if (audioSourceP2 && audioSourceP2.isPlaying) audioSourceP2.Stop();

        clipP1 = clipP2 = null;
        isReady = false;
    }

    public void RestartMicrophones()
    {
        StopMicrophones();
        StartMicrophones();
    }

    // Utility methods
    public float GetLoudnessDBP1()
    {
        return loudnessP1 > 0.001f ? Mathf.Lerp(noiseFloorDb, maxDb, loudnessP1) : noiseFloorDb;
    }

    public float GetLoudnessDBP2()
    {
        return loudnessP2 > 0.001f ? Mathf.Lerp(noiseFloorDb, maxDb, loudnessP2) : noiseFloorDb;
    }

    void OnDisable()
    {
        StopMicrophones();
    }

    void OnDestroy()
    {
        StopMicrophones();
    }
}