using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicrophoneManager11 : MonoBehaviour
{
    [Header("Microphone Settings")]
    [SerializeField] private int sampleSize = 128;
    [SerializeField] private int audioSampleRate = 44100;
    [SerializeField] private bool autoStartOnAwake = true;
    [SerializeField] private int maxRecordLength = 1;

    [Header("Dynamic Threshold Settings")]
    [SerializeField][Range(0.01f, 1.0f)] private float initialThreshold = 0.3f;
    [SerializeField][Range(0.01f, 0.3f)] private float minThreshold = 0.1f;
    [SerializeField][Range(0.3f, 1.0f)] private float maxThreshold = 0.5f;
    [SerializeField][Range(0.01f, 0.2f)] private float environmentNoiseBaseline = 0.05f;
    [SerializeField][Range(0.1f, 5.0f)] private float adaptationSpeed = 2.0f;
    [SerializeField][Range(1.0f, 5.0f)] private float baselineCalibrationTime = 2.0f;
    [SerializeField][Range(1.5f, 5.0f)] private float thresholdMultiplier = 2.5f;

    [Header("Console Display Settings")]
    [SerializeField] private bool showRealTimeInConsole = true;
    [SerializeField] private float consoleUpdateInterval = 1.0f;
    [SerializeField] private bool logThresholdChanges = true;

    // 运行时数据
    private List<string> devices = new List<string>();
    private List<AudioClip> clips = new List<AudioClip>();
    private List<float> currentThresholds = new List<float>();
    private List<float> environmentBaselines = new List<float>();
    private List<float> currentVolumes = new List<float>();
    private List<bool> isCalibrating = new List<bool>();

    private float[] samples;
    private float consoleUpdateTimer = 0f;
    private Coroutine calibrationCoroutine;

    public List<string> Devices => devices;
    public bool IsReady { get; private set; }
    public bool IsCalibrated { get; private set; }

    void Start()
    {
        InitializeMicrophoneManager();

        if (autoStartOnAwake)
        {
            AutoSetupMicrophones();
        }
    }

    private void InitializeMicrophoneManager()
    {
        devices = new List<string>();
        clips = new List<AudioClip>();
        currentThresholds = new List<float>();
        environmentBaselines = new List<float>();
        currentVolumes = new List<float>();
        isCalibrating = new List<bool>();

        int playerCount = 2; // 简化版本固定2个玩家

        for (int i = 0; i < playerCount; i++)
        {
            devices.Add("");
            clips.Add(null);
            currentThresholds.Add(initialThreshold);
            environmentBaselines.Add(environmentNoiseBaseline);
            currentVolumes.Add(0f);
            isCalibrating.Add(true);
        }

        samples = new float[sampleSize];
        IsReady = false;
        IsCalibrated = false;

        Debug.Log("🎤 麦克风管理器初始化完成");
    }

    private void AutoSetupMicrophones()
    {
        try
        {
            string[] availableDevices = Microphone.devices;
            Debug.Log($"🔍 检测到 {availableDevices.Length} 个麦克风设备");

            for (int i = 0; i < availableDevices.Length; i++)
            {
                Debug.Log($"  设备 {i}: {availableDevices[i]}");
            }

            if (availableDevices.Length >= 2)
            {
                UpdateDeviceAndClip(0, availableDevices[0]);
                UpdateDeviceAndClip(1, availableDevices[1]);
                Debug.Log($"✅ 自动分配完成: 玩家1={availableDevices[0]}, 玩家2={availableDevices[1]}");
            }
            else if (availableDevices.Length == 1)
            {
                UpdateDeviceAndClip(0, availableDevices[0]);
                UpdateDeviceAndClip(1, availableDevices[0]);
                Debug.Log($"⚠ 单设备共用: {availableDevices[0]}");
            }
            else
            {
                Debug.LogError("❌ 未找到麦克风设备");
                return;
            }

            StartEnvironmentCalibration();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"麦克风设置失败: {e.Message}");
        }
    }

    private void StartEnvironmentCalibration()
    {
        if (calibrationCoroutine != null)
            StopCoroutine(calibrationCoroutine);

        calibrationCoroutine = StartCoroutine(EnvironmentCalibrationRoutine());
    }

    private IEnumerator EnvironmentCalibrationRoutine()
    {
        Debug.Log("🔧 开始环境噪音校准...");

        // 重置校准状态
        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] != "")
            {
                isCalibrating[i] = true;
                environmentBaselines[i] = environmentNoiseBaseline;
                currentThresholds[i] = initialThreshold;
            }
        }

        yield return new WaitForSeconds(0.5f);

        float timer = 0f;
        while (timer < baselineCalibrationTime)
        {
            for (int i = 0; i < devices.Count; i++)
            {
                if (devices[i] != "")
                {
                    float loudness = GetRawLoudnessFromMic(i);
                    environmentBaselines[i] = 0.95f * environmentBaselines[i] + 0.05f * loudness;
                    currentVolumes[i] = loudness;
                }
            }

            timer += Time.deltaTime;

            // 显示校准进度
            if (Mathf.FloorToInt(timer) > Mathf.FloorToInt(timer - Time.deltaTime))
            {
                Debug.Log($"📊 校准进度: {timer:F1}/{baselineCalibrationTime:F1}秒");
            }

            yield return null;
        }

        // 设置初始阈值
        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] != "")
            {
                float newThreshold = environmentBaselines[i] * thresholdMultiplier;
                currentThresholds[i] = Mathf.Clamp(newThreshold, minThreshold, maxThreshold);
                isCalibrating[i] = false;

                if (logThresholdChanges)
                {
                    Debug.Log($"🎯 玩家{i}校准完成: 环境基线={environmentBaselines[i]:F4}, 初始阈值={currentThresholds[i]:F4}");
                }
            }
        }

        IsCalibrated = true;
        Debug.Log("✅ 环境校准完成！开始动态阈值调整");
    }

    void Update()
    {
        UpdateReadyStatus();
        UpdateDynamicThresholds();
        UpdateCurrentVolumes();
        UpdateConsoleDisplay();

        // 键盘控制
        HandleKeyboardInput();
    }

    private void HandleKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            TestMicrophones();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            ManualRecalibration();
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            PrintCurrentStatus();
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PrintDetailedThresholdInfo();
        }
    }

    private void UpdateReadyStatus()
    {
        IsReady = devices.Count >= 2 &&
                 devices[0] != "" &&
                 devices[1] != "" &&
                 devices[0] != devices[1];
    }

    private void UpdateDynamicThresholds()
    {
        if (!IsCalibrated) return;

        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] == "" || isCalibrating[i]) continue;

            float currentLoudnessValue = currentVolumes[i];

            // 安静时更新环境基线
            if (currentLoudnessValue < currentThresholds[i] * 0.8f)
            {
                environmentBaselines[i] = 0.99f * environmentBaselines[i] + 0.01f * currentLoudnessValue;
            }

            // 动态调整阈值
            float targetThreshold = environmentBaselines[i] * thresholdMultiplier;
            targetThreshold = Mathf.Clamp(targetThreshold, minThreshold, maxThreshold);

            float oldThreshold = currentThresholds[i];
            currentThresholds[i] = Mathf.Lerp(oldThreshold, targetThreshold, adaptationSpeed * Time.deltaTime);

            // 记录显著的阈值变化
            if (logThresholdChanges && Mathf.Abs(oldThreshold - currentThresholds[i]) > 0.01f)
            {
                Debug.Log($"🔄 玩家{i}阈值调整: {oldThreshold:F4} → {currentThresholds[i]:F4} (环境基线: {environmentBaselines[i]:F4})");
            }
        }
    }

    private void UpdateCurrentVolumes()
    {
        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] != "")
            {
                currentVolumes[i] = GetRawLoudnessFromMic(i);
            }
        }
    }

    private void UpdateConsoleDisplay()
    {
        if (!showRealTimeInConsole) return;

        consoleUpdateTimer += Time.deltaTime;
        if (consoleUpdateTimer >= consoleUpdateInterval)
        {
            consoleUpdateTimer = 0f;

            string status = "=== 实时状态 ===\n";
            for (int i = 0; i < devices.Count; i++)
            {
                if (devices[i] != "")
                {
                    bool triggered = currentVolumes[i] > currentThresholds[i];
                    status += $"玩家{i}: 音量={currentVolumes[i]:F4} | 阈值={currentThresholds[i]:F4} | 基线={environmentBaselines[i]:F4} | {(triggered ? "🎤触发" : "静音")}\n";
                }
            }
            Debug.Log(status);
        }
    }

    private float GetRawLoudnessFromMic(int _id)
    {
        if (_id < 0 || _id >= devices.Count || devices[_id] == "" || clips[_id] == null)
            return 0f;

        int micPos = Microphone.GetPosition(devices[_id]) - sampleSize + 1;
        if (micPos < 0)
            return 0;

        clips[_id].GetData(samples, micPos);
        float sum = 0;
        for (int i = 0; i < sampleSize; i++)
            sum += Mathf.Abs(samples[i]);

        return sum / sampleSize;
    }

    public void UpdateDeviceAndClip(int _id, string _device)
    {
        if (_id < 0 || _id >= devices.Count) return;

        if (devices[_id] != "" && Microphone.IsRecording(devices[_id]))
        {
            Microphone.End(devices[_id]);
        }

        devices[_id] = _device;
        clips[_id] = Microphone.Start(_device, true, maxRecordLength, audioSampleRate);

        // 重置状态
        if (_id < isCalibrating.Count)
        {
            isCalibrating[_id] = true;
            environmentBaselines[_id] = environmentNoiseBaseline;
            currentThresholds[_id] = initialThreshold;
        }

        IsCalibrated = false;
    }

    public bool GetLoudnessInput(int _id)
    {
        if (_id < 0 || _id >= currentThresholds.Count)
            return GetRawLoudnessFromMic(_id) > initialThreshold;

        return GetRawLoudnessFromMic(_id) > currentThresholds[_id];
    }

    public float GetCurrentThreshold(int _id)
    {
        if (_id < 0 || _id >= currentThresholds.Count)
            return initialThreshold;
        return currentThresholds[_id];
    }

    public float GetEnvironmentBaseline(int _id)
    {
        if (_id < 0 || _id >= environmentBaselines.Count)
            return environmentNoiseBaseline;
        return environmentBaselines[_id];
    }

    public float GetCurrentVolume(int _id)
    {
        if (_id < 0 || _id >= currentVolumes.Count)
            return 0f;
        return currentVolumes[_id];
    }

    [ContextMenu("手动重新校准")]
    public void ManualRecalibration()
    {
        Debug.Log("🔄 手动重新校准...");
        StartEnvironmentCalibration();
    }

    [ContextMenu("重新检测麦克风")]
    public void RescanMicrophones()
    {
        Debug.Log("🔍 重新检测麦克风...");
        AutoSetupMicrophones();
    }

    [ContextMenu("打印当前状态")]
    public void PrintCurrentStatus()
    {
        Debug.Log("=== 麦克风状态摘要 ===");
        Debug.Log($"系统就绪: {IsReady}");
        Debug.Log($"校准完成: {IsCalibrated}");

        for (int i = 0; i < devices.Count; i++)
        {
            string deviceInfo = devices[i] != "" ? devices[i] : "未连接";
            Debug.Log($"玩家{i}: {deviceInfo}");
            if (devices[i] != "")
            {
                Debug.Log($"  当前音量: {currentVolumes[i]:F4}");
                Debug.Log($"  动态阈值: {currentThresholds[i]:F4}");
                Debug.Log($"  环境基线: {environmentBaselines[i]:F4}");
                Debug.Log($"  触发状态: {GetLoudnessInput(i)}");
            }
        }
    }

    private void PrintDetailedThresholdInfo()
    {
        Debug.Log("=== 详细阈值信息 ===");
        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] != "")
            {
                float ratio = currentVolumes[i] / currentThresholds[i];
                Debug.Log($"玩家{i}: 音量/阈值 = {ratio:F2}x {(ratio > 1 ? "(超过阈值)" : "(低于阈值)")}");
            }
        }
    }

    private void TestMicrophones()
    {
        string[] availableDevices = Microphone.devices;
        Debug.Log($"🎤 麦克风测试 - 找到 {availableDevices.Length} 个设备");

        for (int i = 0; i < Mathf.Min(availableDevices.Length, 2); i++)
        {
            float volume = GetRawLoudnessFromMic(i);
            Debug.Log($"玩家{i}测试: 设备={availableDevices[i]}, 实时音量={volume:F4}");
        }
    }

    void OnDestroy()
    {
        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] != "" && Microphone.IsRecording(devices[i]))
            {
                Microphone.End(devices[i]);
            }
        }
    }

    #region Singleton
    private static MicrophoneManager11 _instance;
    public static MicrophoneManager11 Instance => _instance ??= FindFirstObjectByType<MicrophoneManager11>();
    #endregion
}