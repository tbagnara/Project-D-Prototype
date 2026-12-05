
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


public class VolumeController : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    public Slider MusicSlider;
    public Slider SfxSlider;

    void Start()    // Sets slider values to match the values already assigned // Adjusts for logarithmic scale
    {
        if (audioMixer.GetFloat("MusicVolume", out float dB))
        {
            MusicSlider.value = Mathf.Pow(10f, dB / 20f); 
        }
        if (audioMixer.GetFloat("SFXVolume", out float dB2))
        {
            SfxSlider.value = Mathf.Pow(10f, dB2 / 20f);
        }
    }

    public void OnSliderChange(string slider)   // Changes msuic value based on slider position // Adjusts for logarithmic scale
    {
        if (slider.Equals("Music"))
        {
            float dB = Mathf.Log10(Mathf.Clamp(MusicSlider.value, 0.0001f, 1f)) * 20f;
            audioMixer.SetFloat("MusicVolume", dB);
            AudioManager.Instance.MusicVolume = MusicSlider.value;
        }
        else // The only other option is SFX so defaults to it
        {
            float dB = Mathf.Log10(Mathf.Clamp(SfxSlider.value, 0.0001f, 1f)) * 20f;
            audioMixer.SetFloat("SFXVolume", dB);
        }
    }
}
