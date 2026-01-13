using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// I used vibe coding 🤮🤮🤮

public class LevelAudioVisualizer : MonoBehaviour
{

    public AudioSource BGM;

    [Header("Visualizer")]
    public GameObject BarPrefab; // small cube or custom mesh
    public int NumberOfBars = 128; // visual elements
    public float HeightMultiplier = 500f; // scale multiplier
    public FFTWindow FFTWindow = FFTWindow.BlackmanHarris;
    public float SmoothTime = 0.08f; // smoothing factor (larger = smoother/slower)

    [Header("Advanced")]
    public int Samples = 1024; // must be power of two (e.g., 512, 1024)
    public float MinSample = 0f; 
    public float MaxSample = 1f; 
    public float MinHegiht = 20f; // minimum Y scale

    [Header("Level")]
    public Color ColorLeft;
    public Color ColorRight;
    public float LosingColorScale = 1.5f;
    public float CurrentColorProgress = 0f;
    public float ColorMoveSpeed = 0.2f;
    public float MicrophoneInputMoveSpeed = 0.5f;
    public Vector2 PlayerMicrophoneInput;
    public float MicrophoneMultiplier = 3f;
    public float WinningMultiplier = 3f;

    private List<RectTransform> Bars;
    private float[] Spectrum; // raw spectrum data
    private float[] BandSmoothingVel; // used with SmoothDamp
    private float[] CurrentY; // current heights for smoothing

    void Start()
    {

        this.BGM = SoundManager.Instance.CombatBGMAudioSource;

        this.Spectrum = new float[this.Samples];
        this.Bars = new List<RectTransform>(this.NumberOfBars);
        this.BandSmoothingVel = new float[this.NumberOfBars];
        this.CurrentY = new float[this.NumberOfBars];

        this.CurrentColorProgress = 0f;
        this.PlayerMicrophoneInput = Vector2.zero;

        this.BuildBars();
    }

    void Update()
    {

        this.UpdateMicrophoneInput();
        this.UpdateBarHeight();
        this.UpdateBarColorAndMicrophone();
    }

    private void BuildBars()
    {

        this.Bars.Clear();

        for (int i = 0; i < this.NumberOfBars; i++)
        {
            GameObject ob = Instantiate(this.BarPrefab, this.transform);
            RectTransform rect = ob.GetComponent<RectTransform>();
            this.Bars.Add(rect);
            this.CurrentY[i] = rect.sizeDelta.y;
        }
    }

    private void UpdateMicrophoneInput()
    {

        this.PlayerMicrophoneInput.x = Math.Clamp(this.PlayerMicrophoneInput.x + (PlayerManager.Instance.Players[0].SpecialInput ? 1f : -1f) * this.MicrophoneInputMoveSpeed * Time.deltaTime, 0f, 1f);
        this.PlayerMicrophoneInput.y = Math.Clamp(this.PlayerMicrophoneInput.y + (PlayerManager.Instance.Players[1].SpecialInput ? 1f : -1f) * this.MicrophoneInputMoveSpeed * Time.deltaTime, 0f, 1f);
    }

    private void UpdateBarColorAndMicrophone()
    {
        
        float result = LevelManager.Instance.LevelResult;
        float diff = LevelManager.Instance.LevelDiff;
        int status = (result - diff == 0f) ? 0 : (LevelManager.Instance.LevelResult - LevelManager.Instance.LevelDiff > 0f ? -1 : 1);
        float changed = result;
        if (this.CurrentColorProgress > result)
        {
            if (this.CurrentColorProgress - this.ColorMoveSpeed * Time.deltaTime < result)
                changed = result;
            else
                changed = this.CurrentColorProgress - this.ColorMoveSpeed * Time.deltaTime;
        }
        else if (this.CurrentColorProgress < result)
        {
            if (this.CurrentColorProgress + this.ColorMoveSpeed * Time.deltaTime > result)
                changed = result;
            else
                changed = this.CurrentColorProgress + this.ColorMoveSpeed * Time.deltaTime;
        }
        this.CurrentColorProgress = changed;
        float ratio = (this.CurrentColorProgress + 1) / 2f;

        for (int i = 0; i < this.Bars.Count; i++)
        {

            float cur = (float)i / this.Bars.Count;
            bool isPlayer1 = cur <= ratio;
            this.Bars[i].GetComponent<Image>().color = isPlayer1 ? (status < 0 ? this.ColorLeft / this.LosingColorScale : this.ColorLeft) : (status > 0 ? this.ColorRight / this.LosingColorScale : this.ColorRight);

            // Multi pitch based on microphone input
            
            // this.Bars[i].sizeDelta =
            //     new Vector2(
            //         this.Bars[i].sizeDelta.x,
            //         (this.Bars[i].sizeDelta.y - this.MinHegiht) * (isPlayer1 ?
            //             (this.PlayerMicrophoneInput.x + 1f) * this.MicrophoneMultiplier : 
            //             (this.PlayerMicrophoneInput.y + 1f) * this.MicrophoneMultiplier) + this.MinHegiht);

            // Multi pitch based on winning status
            
            this.Bars[i].sizeDelta =
                new Vector2(
                    this.Bars[i].sizeDelta.x,
                    (this.Bars[i].sizeDelta.y - this.MinHegiht) * ( isPlayer1 ?
                        (status > 0 ? this.WinningMultiplier : 1f) : 
                        (status < 0 ? this.WinningMultiplier : 1f))
                    + this.MinHegiht);
        }
    }

    private void UpdateBarHeight()
    {

        bool disable = !this.BGM.isPlaying || this.BGM.clip == null;

        this.BGM?.GetSpectrumData(this.Spectrum, 0, this.FFTWindow);

        // convert spectrum to frequency bands (logarithmic or linear)
        for (int i = 0; i < this.NumberOfBars; i++)
        {

            float value = disable ? 0 : GetLogBand(i);
            value *= this.HeightMultiplier;

            // Clamp & smoothing
            float target = Mathf.Max(this.MinHegiht, value);
            float smooth = Mathf.SmoothDamp(this.CurrentY[i], target, ref this.BandSmoothingVel[i], this.SmoothTime);
            this.CurrentY[i] = smooth;

            // apply scale and ensure the base sits on y=0
            RectTransform rect = this.Bars[i];
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, this.CurrentY[i]);
        }
    }

    // Logarithmic mapping: more resolution at low frequencies
    private float GetLogBand(int bandIndex)
    {
        int half = this.Samples / 2;

        // Convert normalized MinSample / MaxSample into actual bin indices
        int minBin = Mathf.FloorToInt(MinSample * (half - 1));
        int maxBin = Mathf.FloorToInt(MaxSample * (half - 1));

        minBin = Mathf.Clamp(minBin, 0, half - 1);
        maxBin = Mathf.Clamp(maxBin, 0, half - 1);
        if (maxBin < minBin) maxBin = minBin;

        int range = maxBin - minBin + 1;

        // Logarithmic subdivision inside [minBin..maxBin]
        float logMin = Mathf.Log(1f);
        float logMax = Mathf.Log(range + 1f);

        float startExp = Mathf.Exp(Mathf.Lerp(logMin, logMax, bandIndex / (float)this.NumberOfBars)) - 1f;
        float endExp   = Mathf.Exp(Mathf.Lerp(logMin, logMax, (bandIndex + 1) / (float)this.NumberOfBars)) - 1f;

        int start = minBin + Mathf.FloorToInt(startExp);
        int end   = minBin + Mathf.FloorToInt(endExp);

        start = Mathf.Clamp(start, minBin, maxBin);
        end   = Mathf.Clamp(end,   minBin, maxBin);
        if (end < start) end = start;

        // Weighted average (optional weighting)
        float sum = 0f;
        for (int b = start; b <= end; b++)
            sum += this.Spectrum[b] * (b + 1); // keeps high bins stronger

        float result = sum / (end - start + 1f);
        if (this.BGM.volume > 0)
            result /= this.BGM.volume;

        return result;
    }
}