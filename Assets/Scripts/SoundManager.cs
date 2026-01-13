using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class SoundManager : MonoBehaviour
{

    public readonly int SoundWaitGap = 300;

    public List<AudioClip> SFX;

    public AudioSource CombatBGMAudioSource;
    public AudioSource MenuBGMAudioSource;
    public AudioSource SFXAudioSource;

    public void StartCombatBGM()
    {

        this.CombatBGMAudioSource.pitch = 1f;
        this.CombatBGMAudioSource.Play();
    }

    public void StopCombatBGM()
    {

        this.CombatBGMAudioSource.Stop();
    }

    public void StartMenuBGM()
    {

        this.MenuBGMAudioSource.Play();
    }

    public void StopMenuBGM()
    {

        this.MenuBGMAudioSource.Stop();
    }

    public void ChangeBGMPitch(float _pitch)
    {
        this.CombatBGMAudioSource.pitch = _pitch;
    }
    
    public float StartSFX(string _id, float _volume = 1f)
    {

        AudioClip clip = null;
        foreach (var sfx in this.SFX)
        {
            if (sfx.name == _id)
            {
                clip = sfx;
                break;
            }
        }

        if (clip == null)
            return 0;
        
        return this.StartSFX(clip, _volume);
    }

    public float StartSFX(AudioClip _clip, float _volume = 1f)
    {
        
        this.SFXAudioSource.PlayOneShot(_clip, _volume);
        return _clip.length;
    }
    
    #region Singleton

    private static SoundManager _instance;
    public static SoundManager Instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<SoundManager>();
            }
            return _instance;
        }
    }

    #endregion
}
