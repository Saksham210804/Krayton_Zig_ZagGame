
using UnityEngine;

public class GameplayVolume : MonoBehaviour
{
   
    public static readonly string bgPlayerprefs = "bgPlayerprefs";
    public static readonly string sfxPlayerprefs = "sfxPlayerprefs";
   
    private float bgfloat, sfxfloat;
    public AudioSource bgAudio;
    public AudioSource[] sfxAudio;


    private void Awake()
    {
        ContinueSettings();    
    }


    private void ContinueSettings()
    {
        bgfloat = PlayerPrefs.GetFloat(bgPlayerprefs);
        sfxfloat = PlayerPrefs.GetFloat(sfxPlayerprefs);
        bgAudio.volume = bgfloat;
        foreach (AudioSource source in sfxAudio)
        {
            source.volume = sfxfloat;
        }
    }
}
