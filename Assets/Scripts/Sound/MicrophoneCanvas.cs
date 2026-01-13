using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class MicrophoneCanvas : MonoBehaviour
{

    // [SerializeField] private string TrueReadyText = "Ready";
    // [SerializeField] private string FalseReadyText = "Not Ready";
    [SerializeField] private List<string> DeviceList;
    
    [SerializeField] private int PlayerID;
    [SerializeField] private TMP_Dropdown Dropdown;
    // [SerializeField] private RectTransform Bars;
    [SerializeField] private Slider ThresholdSlider;
    [SerializeField] private TextMeshProUGUI ThresholdText;
    // [SerializeField] private TextMeshProUGUI ReadyText;

    void Start()
    {

        this.DeviceList = new();
        this.ThresholdSlider.value = MicrophoneManager.Instance.DefaultValidThreshold;
    }

    void Update()
    {

        // this.UpdateLoudnessBar();
        this.UpdateDeviceList();
        this.UpdateSelecting();
        this.UpdateThreshold();
        // this.UpdateStatus();
    }
    
    // private void UpdateLoudnessBar()
    // {
        
    //     for (int i = 0; i < this.Bars.Count; i++)
    //     {
    //         if (MicrophoneManager.Instance.Devices[i] != "")
    //         {
    //             this.Bars[i].localScale = new Vector2(MicrophoneManager.Instance.GetLoudnessFromMic(i), 1f);
    //             this.Bars[i].GetComponent<Image>().color = MicrophoneManager.Instance.GetLoudnessInput(i) ? Color.green : Color.red;
    //         }
    //         else
    //         {
    //             this.Bars[i].localScale = new Vector2(0f, 1f);
    //         }
    //     }
    // }

    private void UpdateDeviceList()
    {

        List<string> devices = Microphone.devices.ToList();
        if (this.DeviceList.Count == devices.Count)
            return;

        this.DeviceList = devices;

        this.Dropdown.ClearOptions();
        List<TMP_Dropdown.OptionData> datas = new();
        TMP_Dropdown.OptionData data = new();
        data.text = "";
        datas.Add(data);
        foreach (string device in devices)
        {
            data = new();
            data.text = device;
            datas.Add(data);
        }
        this.Dropdown.AddOptions(datas);
        
        this.Dropdown.value = this.Dropdown.options.FindIndex(option => option.text == MicrophoneManager.Instance.Devices[this.PlayerID]);
    }

    private void UpdateSelecting()
    {
        
        string device = this.Dropdown.options[this.Dropdown.value].text;
        if (MicrophoneManager.Instance.Devices[this.PlayerID] != device)
            MicrophoneManager.Instance.UpdateDeviceAndClip(this.PlayerID, device);
    }

    private void UpdateThreshold()
    {

        MicrophoneManager.Instance.ValidThreshold[this.PlayerID] = this.ThresholdSlider.value;
        this.ThresholdText.text = "Threshold: " + this.ThresholdSlider.value.ToString("F2");
    }
    
    // private void UpdateStatus()
    // {
    //     this.ReadyText.text = MicrophoneManager.Instance.IsReady ? this.TrueReadyText : this.FalseReadyText;
    //     this.ReadyText.color = MicrophoneManager.Instance.IsReady ? Color.green : Color.red;
    // }
}
