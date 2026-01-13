using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class EffectManager : MonoBehaviour
{


    public float HitStopGap = 0.01f;
    public float HitStopTime = 0.18f;
    public float HitStopTimeScale = 0f;

    public float DashStopGap = 0.01f;
    public float DashStopTime = 0.18f;
    public float DashStopTimeScale = 0.1f;

    public float WallStopGap = 0.01f;
    public float WallStopTime = 0.1f;
    public float WallStopTimeScale = 0.1f;

    public float PitchChange = 0.8f;
    public Color HitStopLongColor = new Color(1f, 0f, 0f, 0.9f);
    public float ShakeSize = 0.1f;
    public int ColorTime = 100;
    public float EnvironmentZChange = 0.5f;
    public int DashGhostTime = 8;
    public float DashGhostGap = 0.2f;
    public GameObject RunEffectPrefab;
    public GameObject HitEffectPrefab;
    public GameObject DodgeEffectPrefab;
    public GameObject JumpEffectPrefab;
    public GameObject ColorEffectPrefab;
    public GameObject TimeIsUpPrefab;
    public GameObject WallBounceEffectPrefab;
    public GameObject CharacterDeadEffectPrefab;


    public void RunEffect(Player _player, bool _isRight)
    {
        _ = this.RunEffectFlow(_player, _isRight);
    }
    
    public void JumpEffect(Player _player)
    {
        _ = this.JumpEffectFlow(_player);
    }

    public void DashEffect(Player _player)
    {
        // _ = this.DashEffectFlow(_player);
    }

    public void DashStop(Player _player)
    {
        _ = this.DashStopFlow(_player);
    }

    public void HitStop(Transform _character)
    {
        _ = this.HitStopFlow(_character);
    }

    public void WallStop(Transform _character, Quaternion _direction)
    {
        _ = this.WallStopFlow(_character, _direction);
    }

    public void CharacterDeadEffect(Transform _character, Quaternion _direction)
    {
        _ = this.CharacterDeadEffectFlow(_character, _direction);
    }

    public void ColorEffect(Camera _camera, int _time, Color _color)
    {
        _ = this.ColorEffectFlow(_camera, _time, _color);
    }

    public void BGMPitchEffect(float _pitch, float _start, float _wait, float _end)
    {
        
        _ = this.BGMPitchEffectFlow(_pitch, _start, _wait, _end);
    }

    public async Task JumpEffectFlow(Player _player)
    {

        GameObject ob = Instantiate(this.JumpEffectPrefab, position: _player.Rigidbody.transform.position, rotation: Quaternion.identity);
        await Task.Yield();
        _ = this.DestroyEffect(ob);
    }
    
    public async Task RunEffectFlow(Player _player, bool _isRight)
    {

        GameObject ob = Instantiate(this.RunEffectPrefab, position: _player.Rigidbody.transform.position, rotation: Quaternion.identity);
        await Task.Yield();
        ob.transform.localScale = new Vector3(_isRight ? 1 : -1, 1, 1);
        _ = this.DestroyEffect(ob);
    }
    
    public async Task DashEffectFlow(Player _player)
    {

        await Task.Delay(100);

        int count = 0;
        while(count < this.DashGhostTime)
        {

            GameObject ob = Instantiate(this.DodgeEffectPrefab, position: _player.Rigidbody.transform.position + Vector3.up, rotation: Quaternion.identity);
            SpriteRenderer renderer = ob.GetComponentInChildren<SpriteRenderer>();
            renderer.transform.position = _player.SpriteRenderer.transform.position;
            renderer.transform.rotation = _player.SpriteRenderer.transform.rotation;
            renderer.transform.localScale = _player.SpriteRenderer.transform.localScale;
            renderer.flipX = _player.IsRight;
            renderer.sprite = _player.SpriteRenderer.sprite;
            _ = this.DestroyEffect(ob);
            await Task.Delay((int)(this.DashGhostGap * 1000));
            count++;
        }
    }

    public async Task HitStopFlow(Transform _character)
    {

        SoundManager.Instance.StartSFX("hit2");
        LevelManager.Instance.Environment.transform.position += Vector3.forward * this.EnvironmentZChange;
        GameObject hitOb = Instantiate(this.HitEffectPrefab, position: _character.parent.transform.position + Vector3.up, rotation: Quaternion.identity);

        this.ColorEffect(CameraManager.Instance.Cameras[2], (int)(this.HitStopTime * 1000) * 2, this.HitStopLongColor);
        this.ColorEffect(CameraManager.Instance.Cameras[2], this.ColorTime, Color.white);

        Camera environmentCamera = CameraManager.Instance.Cameras[3];

        Vector3 characterOriginal = _character.localPosition;
        Vector3 cameraOriginal = environmentCamera.transform.localPosition;

        Action<float> action = null;
        void Action(float _progress)
        {
            _character.localPosition = characterOriginal + UnityEngine.Random.insideUnitSphere * this.ShakeSize;
            environmentCamera.transform.localPosition = cameraOriginal + UnityEngine.Random.insideUnitSphere * this.ShakeSize;
        }
        action += Action;
        await this.TimeStopFlow(this.HitStopTimeScale, this.HitStopTime, this.HitStopGap, action);
        
        _character.localPosition = characterOriginal;
        environmentCamera.transform.localPosition = cameraOriginal;
        SoundManager.Instance.ChangeBGMPitch(1f);

        SoundManager.Instance.StartSFX("cheering");

        LevelManager.Instance.Environment.transform.position -= Vector3.forward * this.EnvironmentZChange;

        _ = this.DestroyEffect(hitOb);
    }

    public async Task DashStopFlow(Player _player)
    {

        SoundManager.Instance.StartSFX("dash_success");
        GameObject ob = Instantiate(this.DodgeEffectPrefab, position: _player.Rigidbody.transform.position + Vector3.up, rotation: Quaternion.identity);
        ob.transform.localScale = new Vector2(_player.IsRight ? -1 : 1, 1);

        foreach (SpriteRenderer renderer in ob.GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.transform.position = _player.SpriteRenderer.transform.position;
            renderer.transform.rotation = _player.SpriteRenderer.transform.rotation;
            renderer.transform.localScale = _player.SpriteRenderer.transform.localScale;
            renderer.sprite = _player.SpriteRenderer.sprite;
        }
        
        this.ColorEffect(CameraManager.Instance.Cameras[2], (int)(this.DashStopTime * 1000), new Color(0f, 0f, 0f, 0.6f));
        this.BGMPitchEffect(this.PitchChange, this.DashStopTime / 2f, this.DashStopTime / 2f, this.DashStopTime / 2f);

        Action<float> action = null;
        await this.TimeStopFlow(this.DashStopTimeScale, this.DashStopTime, this.DashStopGap, action);

        _ = this.DestroyEffect(ob);
    }

    public async Task WallStopFlow(Transform _character, Quaternion _direction)
    {

        SoundManager.Instance.StartSFX("hit1");
        
        GameObject ob = Instantiate(this.WallBounceEffectPrefab, position: _character.transform.position, rotation: _direction);
        Action<float> action = null;
        await this.TimeStopFlow(this.WallStopTimeScale, this.WallStopTime, this.WallStopGap, action);
        _ = this.DestroyEffect(ob);
    }
    
    public async Task ColorEffectFlow(Camera _camera, int _time, Color _color)
    {
        
        GameObject ob = Instantiate(this.ColorEffectPrefab, _camera.transform);
        ob.GetComponent<Canvas>().worldCamera = _camera;
        ob.GetComponent<Image>().color = _color;
        _ = this.DestroyEffect(ob, _time);
    }

    public async Task CharacterDeadEffectFlow(Transform _character, Quaternion _direction)
    {

        SoundManager.Instance.StartSFX("explode2", 2f);
        SoundManager.Instance.StartSFX("explode", 0.8f);
        SoundManager.Instance.StartSFX("hit1");
        GameObject ob = Instantiate(this.CharacterDeadEffectPrefab, position: _character.transform.position, rotation: _direction);
        _ = this.DestroyEffect(ob);
    }

    public async Task TimeIsUpEffectFlow(Camera _camera)
    {
        
        GameObject ob = Instantiate(this.TimeIsUpPrefab, _camera.transform);
        ob.GetComponent<Canvas>().worldCamera = _camera;

        int time = (int)(ob.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length * 1000);
        
        await Task.Delay(time);
        _ = this.DestroyEffect(ob, 0);
    }

    public async Task BGMPitchEffectFlow(float _pitch, float _start, float _wait, float _end)
    {

        float originalPitch = SoundManager.Instance.CombatBGMAudioSource.pitch;

        float gap = 0.01f;
        float timer = 0f;
        while(timer < _start)
        {
            await Task.Delay((int)(gap * 1000));
            timer += gap;
            float pitch = Mathf.Lerp(originalPitch, _pitch, timer / _start);
            SoundManager.Instance.ChangeBGMPitch(pitch);
        }

        SoundManager.Instance.ChangeBGMPitch(_pitch);

        timer = 0f;
        while (timer < _wait)
        {
            await Task.Delay((int)(gap * 1000));
            timer += gap;
        }

        timer = 0f;
        while (timer < _end)
        {
            await Task.Delay((int)(gap * 1000));
            timer += gap;
            float pitch = Mathf.Lerp(_pitch, originalPitch, timer / _end);
            SoundManager.Instance.ChangeBGMPitch(pitch);
        }

        SoundManager.Instance.ChangeBGMPitch(originalPitch);
    }

    public async Task TimeStopFlow(float _scale, float _time, float _gap, Action<float> _gapAction)
    {

        Time.timeScale = _scale;

        float timer = _time;
        while (timer >= 0f)
        {

            _gapAction?.Invoke(timer/_time);
            await Task.Delay((int)(_gap * 1000));
            timer -= _gap;
        }

        Time.timeScale = 1;
    }
    
    private async Task DestroyEffect(GameObject _ob, int _time = 1000)
    {
        await Task.Delay(_time);
        Destroy(_ob);
    }

    #region Singleton

    private static EffectManager _instance;
    public static EffectManager Instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<EffectManager>();
            }
            return _instance;
        }
    }

    #endregion
}
