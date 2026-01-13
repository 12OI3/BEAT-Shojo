using System.Collections.Generic;
using UnityEngine;

public class MicrophoneManager : MonoBehaviour
{

    [SerializeField] private GameObject DebugCanvas;

    public List<string> Devices;
    public List<AudioClip> Clips;
    public Dictionary<string, float> CurrentLoudness;
    public List<float> ValidThreshold;
    public float DefaultValidThreshold = 0.3f;
    public int SampleSize = 128;
    private bool IsDebug = false;
    public bool IsReady = false;
    private float[] Samples;

    void Start() 
    {

        this.CurrentLoudness = new();
        this.Devices = new();
        this.Clips = new();
        for(int i = 0; i < PlayerManager.Instance.MaxPlayer; i++)
        {
            this.Devices.Add("");
            this.ValidThreshold.Add(this.DefaultValidThreshold);
            this.Clips.Add(null);
        }
        this.Samples = new float[this.SampleSize];
        this.IsDebug = DebugCanvas.activeSelf;
        this.IsReady = false;
    }

    void Update()
    {

        // if (Input.GetKeyDown(KeyCode.M))
        //     this.ToggleMircophoneDebug();

        this.IsReady = this.Devices[0] != "" && this.Devices[1] != "" && this.Devices[0] != this.Devices[1];
    }

    void LateUpdate()
    {
        
        this.CurrentLoudness = new();
    }

    public float GetLoudnessFromMic(int _id)
    {

        if (this.Devices[_id] == "")
            return 0f;

        if (this.CurrentLoudness.ContainsKey(this.Devices[_id]))
            return this.CurrentLoudness[this.Devices[_id]];

        int micPos = Microphone.GetPosition(this.Devices[_id]) - this.SampleSize + 1;
        if (micPos < 0)
            return 0;

        this.Clips[_id].GetData(Samples, micPos);
        float sum = 0;
        for (int i = 0; i < this.SampleSize; i++)
            sum += Mathf.Abs(Samples[i]);

        this.CurrentLoudness.Add(this.Devices[_id], sum / this.SampleSize);
        return sum / this.SampleSize;
    }
    
    public void UpdateDeviceAndClip(int _id, string _device)
    {

        this.Devices[_id] = _device;
        this.Clips[_id] = Microphone.Start(_device, true, 1, 44100);
    }

    public bool GetLoudnessInput(int _id) => this.GetLoudnessFromMic(_id) > this.ValidThreshold[_id];

    private void ToggleMircophoneDebug()
    {
        this.IsDebug = !this.IsDebug;
        this.DebugCanvas.SetActive(this.IsDebug);
    }

    #region Singleton

    private static MicrophoneManager _instance;
    public static MicrophoneManager Instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<MicrophoneManager>();
            }
            return _instance;
        }
    }

    #endregion
}
