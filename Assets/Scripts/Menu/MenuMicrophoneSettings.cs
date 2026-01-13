using UnityEngine;

public class MenuMicrophoneSettings : MonoBehaviour
{

    public GameObject MicrophoneSettings;
    
    void Update()
    {
        
        if(MenuManager.Instance.CurrentState == MenuState.Characters)
        {

            if (Input.GetKeyDown(KeyCode.M))
            {
                this.ToggleMicrophoneSetting();
            }
        }
        else
        {
            this.ToggleMicrophoneSetting(false);
        }
    }

    public void ToggleMicrophoneSetting() => this.ToggleMicrophoneSetting(!this.MicrophoneSettings.activeSelf);
    public void ToggleMicrophoneSetting(bool _on) => this.MicrophoneSettings.SetActive(_on);
}