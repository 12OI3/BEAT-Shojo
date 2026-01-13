using UnityEngine;
using System.Collections;
using UnityEngine.Windows.Speech;
using System.Collections.Generic;
using Debug = UnityEngine.Debug;

public class SpeechRecognition : MonoBehaviour
{
    [Header("Voice Commands")]
    public string[] voiceCommands = {
        "attack p1", "attack p2", "defend", "jump",
        "special", "power", "combo", "ultimate", "dash"
    };

    [Header("Settings")]
    public ConfidenceLevel confidenceLevel = ConfidenceLevel.Medium;
    [Range(0.02f, 0.1f)]
    public float processingDelay = 0.03f;
    public bool enableLowLatencyMode = true;
    public float estimatedRecognitionLatency = 60f;

    [Header("Performance")]
    public float totalLatency = 0f;
    public float processingLatency = 0f;
    public float averageLatency = 0f;

    [Header("Status")]
    public string currentStatus = "Initializing";
    public int commandsProcessed = 0;
    public string lastRecognizedCommand = "None";

    private KeywordRecognizer voiceRecognizer;
    private bool isProcessing = false;
    private List<string> currentCommandList = new List<string>();
    private Queue<float> latencyHistory = new Queue<float>();
    private const int LATENCY_HISTORY_SIZE = 10;
    private float lastCommandTime = 0f;

    void Awake()
    {
        Debug.Log("🗣️ SpeechRecognition: Awake called");

        Application.targetFrameRate = 144;
        QualitySettings.vSyncCount = 0;

#if !UNITY_EDITOR
        UnityEngine.Scripting.GarbageCollector.GCMode = 
            UnityEngine.Scripting.GarbageCollector.Mode.Disabled;
#endif

        PreAllocateMemory();
    }

    void PreAllocateMemory()
    {
        Debug.Log("🗣️ Pre-allocating memory for latency history");
        latencyHistory = new Queue<float>(LATENCY_HISTORY_SIZE);
        for (int i = 0; i < LATENCY_HISTORY_SIZE; i++)
        {
            latencyHistory.Enqueue(0f);
        }
    }

    void Start()
    {
        Debug.Log("🗣️ SpeechRecognition: Starting initialization");
        InitializeVoiceRecognizer();
    }

    void InitializeVoiceRecognizer()
    {
        Debug.Log("🗣️ Initializing voice recognizer...");
        CleanupRecognizer();

        currentCommandList = new List<string>(voiceCommands);
        Debug.Log($"🗣️ Loaded {currentCommandList.Count} voice commands");

        try
        {
            if (PhraseRecognitionSystem.Status != SpeechSystemStatus.Running)
            {
                Debug.Log("🗣️ Restarting PhraseRecognitionSystem");
                PhraseRecognitionSystem.Restart();
            }

            voiceRecognizer = new KeywordRecognizer(currentCommandList.ToArray(), confidenceLevel);
            voiceRecognizer.OnPhraseRecognized += OnVoiceCommandRecognized;
            voiceRecognizer.Start();

            currentStatus = "Voice Recognition Active";
            Debug.Log("✅ SpeechRecognition: System started successfully!");
            Debug.Log($"🗣️ Listening for: {string.Join(", ", currentCommandList)}");

            // Reset processing state
            isProcessing = false;
        }
        catch (System.Exception e)
        {
            currentStatus = "Initialization Failed";
            Debug.LogError($"❌ SpeechRecognition: Failed to start - {e.Message}");
        }
    }

    void OnVoiceCommandRecognized(PhraseRecognizedEventArgs args)
    {
        Debug.Log($"🔊 Voice Recognition: Raw command received - '{args.text}' (Confidence: {args.confidence})");

        // Update last recognized command for debugging
        lastRecognizedCommand = args.text;

        if (isProcessing)
        {
            Debug.Log($"⚠️ Voice Recognition: System busy processing, skipping '{args.text}'");
            Debug.Log($"🔄 Current isProcessing state: {isProcessing}");
            return;
        }

        float timeSinceLastCommand = Time.realtimeSinceStartup - lastCommandTime;
        if (timeSinceLastCommand < 0.1f)
        {
            Debug.Log($"⚠️ Voice Recognition: Command too frequent ({timeSinceLastCommand:F2}s), skipping '{args.text}'");
            return;
        }

        if (enableLowLatencyMode && args.confidence == ConfidenceLevel.High)
        {
            Debug.Log($"⚡ Voice Recognition: Using FAST PATH for '{args.text}' (High confidence)");
            StartCoroutine(ProcessVoiceCommandFast(args.text, args.confidence));
        }
        else
        {
            Debug.Log($"🔄 Voice Recognition: Using STANDARD PATH for '{args.text}'");
            StartCoroutine(ProcessVoiceCommand(args.text, args.confidence));
        }
    }

    IEnumerator ProcessVoiceCommandFast(string command, ConfidenceLevel confidence)
    {
        // Set processing flag immediately
        isProcessing = true;
        Debug.Log($"🔒 FAST PATH: Lock acquired for '{command}'");

        lastCommandTime = Time.realtimeSinceStartup;
        float processStartTime = Time.realtimeSinceStartup;

        Debug.Log($"🎯 FAST PATH: Executing '{command}' immediately");
        ExecuteGameCommand(command);

        // Very short delay for fast path
        yield return new WaitForSeconds(0.02f);

        // Calculate latency
        processingLatency = (Time.realtimeSinceStartup - processStartTime) * 1000;
        totalLatency = estimatedRecognitionLatency + processingLatency;

        UpdateLatencyStats();

        Debug.Log($"⚡ FAST PATH Complete - Total: {totalLatency:F1}ms (Recognition: {estimatedRecognitionLatency}ms + Processing: {processingLatency:F1}ms)");

        // Release processing flag
        isProcessing = false;
        Debug.Log($"🔓 FAST PATH: Lock released for '{command}'");
    }

    IEnumerator ProcessVoiceCommand(string command, ConfidenceLevel confidence)
    {
        // Set processing flag immediately
        isProcessing = true;
        Debug.Log($"🔒 STANDARD PATH: Lock acquired for '{command}'");

        lastCommandTime = Time.realtimeSinceStartup;
        float processStartTime = Time.realtimeSinceStartup;

        string confidenceText = GetConfidenceLevelText(confidence);
        Debug.Log($"🎯 STANDARD PATH: Executing '{command}' (Confidence: {confidenceText})");

        ExecuteGameCommand(command);

        float dynamicDelay = CalculateDynamicDelay(confidence, command);
        Debug.Log($"⏱️ Using dynamic delay: {dynamicDelay:F3}s for '{command}'");
        yield return new WaitForSeconds(dynamicDelay);

        processingLatency = (Time.realtimeSinceStartup - processStartTime) * 1000;
        totalLatency = estimatedRecognitionLatency + processingLatency;

        UpdateLatencyStats();

        Debug.Log($"📊 Command '{command}' Complete - Total Latency: {totalLatency:F1}ms");
        Debug.Log($"📈 Current Stats - Average: {averageLatency:F1}ms, Total Commands: {commandsProcessed}");

        // Release processing flag
        isProcessing = false;
        Debug.Log($"🔓 STANDARD PATH: Lock released for '{command}'");
    }

    float CalculateDynamicDelay(ConfidenceLevel confidence, string command)
    {
        float baseDelay = 0.03f;

        switch (confidence)
        {
            case ConfidenceLevel.High:
                baseDelay *= 0.7f;
                Debug.Log($"🎯 High confidence - reducing delay to {baseDelay:F3}s");
                break;
            case ConfidenceLevel.Medium:
                baseDelay *= 1.0f;
                Debug.Log($"🎯 Medium confidence - using base delay {baseDelay:F3}s");
                break;
            case ConfidenceLevel.Low:
                baseDelay *= 1.3f;
                Debug.Log($"🎯 Low confidence - increasing delay to {baseDelay:F3}s");
                break;
        }

        if (command.Contains("attack") || command.Contains("defend"))
        {
            baseDelay *= 0.8f;
            Debug.Log($"⚔️ Combat command '{command}' - further reducing delay to {baseDelay:F3}s");
        }

        float finalDelay = Mathf.Clamp(baseDelay, 0.02f, 0.1f);
        Debug.Log($"⏱️ Final calculated delay for '{command}': {finalDelay:F3}s");

        return finalDelay;
    }

    void ExecuteGameCommand(string command)
    {
        //Debug.Log($"🎮 [{totalCommandsReceived}] Executing game command: {command}");

        // Find and notify triangle controller
        TriangleColorController triangleController = FindObjectOfType<TriangleColorController>();
        if (triangleController != null)
        {
            triangleController.HandleVoiceCommand(command);
        }
        else
        {
            Debug.LogWarning("🎮 No TriangleColorController found in scene");
        }

        switch (command.ToLower())
        {
            case "attack p1":
                Debug.Log("💥 Game Command: Player 1 Basic Attack");
                break;
            case "attack p2":
                Debug.Log("💥 Game Command: Player 2 Basic Attack");
                break;
            case "defend":
                Debug.Log("🛡️ Game Command: Defend Stance");
                break;
            case "jump":
                Debug.Log("🌟 Game Command: Jump Action");
                break;
            case "special":
                Debug.Log("✨ Game Command: Special Ability - Fireball");
                break;
            case "power":
                Debug.Log("⚡ Game Command: Power Attack - Heavy Strike");
                break;
            case "combo":
                Debug.Log("🌀 Game Command: Combo Move - Triple Strike");
                break;
            case "ultimate":
                Debug.Log("🔥 Game Command: Ultimate Ability - Super Nova");
                break;
            case "dash":
                Debug.Log("💨 Game Command: Dash Movement");
                break;
            default:
                Debug.Log("❓ Game Command: Unknown command - " + command);
                break;
        }
    }

    string GetConfidenceLevelText(ConfidenceLevel level)
    {
        switch (level)
        {
            case ConfidenceLevel.High: return "High";
            case ConfidenceLevel.Medium: return "Medium";
            case ConfidenceLevel.Low: return "Low";
            default: return "Unknown";
        }
    }

    void UpdateLatencyStats()
    {
        commandsProcessed++;
        if (latencyHistory.Count >= LATENCY_HISTORY_SIZE)
        {
            latencyHistory.Dequeue();
        }
        latencyHistory.Enqueue(totalLatency);

        float sum = 0f;
        foreach (float latency in latencyHistory)
        {
            sum += latency;
        }
        averageLatency = sum / latencyHistory.Count;

        Debug.Log($"📈 Stats Updated - Commands: {commandsProcessed}, Current Latency: {totalLatency:F1}ms, Average: {averageLatency:F1}ms");
    }

    void CleanupRecognizer()
    {
        if (voiceRecognizer != null)
        {
            if (voiceRecognizer.IsRunning)
                voiceRecognizer.Stop();

            voiceRecognizer.OnPhraseRecognized -= OnVoiceCommandRecognized;
            voiceRecognizer.Dispose();
            voiceRecognizer = null;
            Debug.Log("🗣️ Voice recognizer cleaned up");
        }

        // Reset processing state
        isProcessing = false;
    }

    void Update()
    {
        // Display current state for debugging
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log($"🔍 System State - isProcessing: {isProcessing}, Last Command: {lastRecognizedCommand}, Status: {currentStatus}");
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("🔄 Voice Recognition: Restarting system");
            InitializeVoiceRecognizer();
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            Debug.Log($"📊 Latency Stats: Current: {totalLatency:F1}ms, Average: {averageLatency:F1}ms, Commands: {commandsProcessed}");
            Debug.Log($"🔍 Processing State: isProcessing = {isProcessing}");
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            AddVoiceCommand("heal");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            AddVoiceCommand("teleport");
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            RemoveVoiceCommand("dash");
        }
    }

    public void AddVoiceCommand(string newCommand)
    {
        if (currentCommandList.Contains(newCommand))
        {
            Debug.Log("ℹ️ Voice Recognition: Command already exists - " + newCommand);
            return;
        }

        Debug.Log("➕ Voice Recognition: Adding new command - " + newCommand);
        currentCommandList.Add(newCommand);
        RestartRecognizerWithNewCommands();
    }

    public void RemoveVoiceCommand(string commandToRemove)
    {
        if (!currentCommandList.Contains(commandToRemove))
        {
            Debug.Log("ℹ️ Voice Recognition: Command not found - " + commandToRemove);
            return;
        }

        Debug.Log("➖ Voice Recognition: Removing command - " + commandToRemove);
        currentCommandList.Remove(commandToRemove);
        RestartRecognizerWithNewCommands();
    }

    public void UpdateAllCommands(string[] newCommands)
    {
        Debug.Log("🔄 Voice Recognition: Updating all commands");
        currentCommandList = new List<string>(newCommands);
        RestartRecognizerWithNewCommands();
    }

    void RestartRecognizerWithNewCommands()
    {
        if (voiceRecognizer != null && voiceRecognizer.IsRunning)
        {
            Debug.Log("🔄 Voice Recognition: Restarting with updated command list");
            InitializeVoiceRecognizer();
        }
    }

    public string[] ActiveCommands
    {
        get { return currentCommandList.ToArray(); }
    }

    void OnDestroy()
    {
        Debug.Log("🗣️ SpeechRecognition: OnDestroy called");
        CleanupRecognizer();
        if (PhraseRecognitionSystem.Status == SpeechSystemStatus.Running)
        {
            PhraseRecognitionSystem.Shutdown();
            Debug.Log("🗣️ PhraseRecognitionSystem shut down");
        }
    }
}