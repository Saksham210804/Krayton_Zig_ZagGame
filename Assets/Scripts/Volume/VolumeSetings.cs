
using UnityEngine;
using UnityEngine.UI;

public class VolumeSetings : MonoBehaviour
{
    public static readonly string firstPlay = "firstPlay";
    public static readonly string bgPlayerprefs = "bgPlayerprefs";
    public static readonly string sfxPlayerprefs = "sfxPlayerprefs";
    private int firstPlayInt;
    public Slider bgSlider, sfxSlider;
    private float bgfloat, sfxfloat;
    public AudioSource bgAudio;
    public AudioSource[] sfxAudio;

    void Start()
    {
        firstPlayInt = PlayerPrefs.GetInt(firstPlay);

        if (firstPlayInt == 0)
        {
            bgfloat = 0.5f;
            sfxfloat = 0.75f;
            bgSlider.value = bgfloat;
            sfxSlider.value = sfxfloat;
            PlayerPrefs.SetFloat(bgPlayerprefs, bgfloat);
            PlayerPrefs.SetFloat(sfxPlayerprefs, sfxfloat);
            PlayerPrefs.SetInt(firstPlay, -1);
        }
        else
        {
            bgfloat = PlayerPrefs.GetFloat(bgPlayerprefs);
            bgSlider.value = bgfloat;
            sfxfloat = PlayerPrefs.GetFloat(sfxPlayerprefs);
            sfxSlider.value = sfxfloat;

        }
        bgfloat = PlayerPrefs.GetFloat(bgPlayerprefs);
        bgSlider.value = bgfloat;
        sfxfloat = PlayerPrefs.GetFloat(sfxPlayerprefs);
        sfxSlider.value = sfxfloat;
    }

    public void SaveSoundSetting()
    {
        PlayerPrefs.SetFloat(bgPlayerprefs, bgSlider.value);
        PlayerPrefs.SetFloat(sfxPlayerprefs, sfxSlider.value);
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            SaveSoundSetting();
        }
    }

    public void UpdateSound()
    {
        bgAudio.volume = bgSlider.value;
        foreach (AudioSource source in sfxAudio)
        {
            source.volume = sfxSlider.value;
        }
    }
}
