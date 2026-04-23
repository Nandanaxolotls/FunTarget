using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public AudioClip click;
    public AudioClip coundDown;
    public AudioClip betChipsSound;
    public AudioClip closeclick;
    public AudioClip ChipbettingSound;
    public AudioClip cardFlipSound;
    public AudioClip placeAbdStopBetPopupSound;
    public AudioClip BgbgMusicClip;
    public AudioClip BgbgMusicClipAviator;

    public AudioSource BtnClickaudioSource;
    public AudioSource audioSource;
    public AudioSource audioSourceBGMusic;

    public Toggle music;
    public Toggle sound;


    [Header("Aviator Sounds")]
    public AudioClip rocketMove;
    public AudioClip rocketdestroy;
    public static SoundManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        PlayerPrefs.SetInt("MusicEnabled", 0);
        PlayerPrefs.SetInt("SoundEnabled", 0);
    }
    public void PlayBGMusic()
    {
        audioSourceBGMusic.clip= BgbgMusicClip;
        audioSourceBGMusic.Play();
    } 
    public void StopBGMusic()
    {
        if(audioSourceBGMusic)
        audioSourceBGMusic.Stop();
    }

    public void PlayClickSound()
    {
        BtnClickaudioSource.PlayOneShot(click);
    }  
    public void PlayChipSelectSound()
    {
        BtnClickaudioSource.PlayOneShot(betChipsSound);
    } 
    public void PlayCounDownSound()
    {
        audioSource.PlayOneShot(coundDown);
    }
    public void PlayClickCloseSound()
    {
        BtnClickaudioSource.PlayOneShot(closeclick);
    }
    public void PlayChipBettingSound()
    {
        audioSource.PlayOneShot(ChipbettingSound);

    } 
    public void PlayAviatorCrashSound()
    {
        audioSource.PlayOneShot(rocketdestroy);

    }
    public void PlayAviatorRocketSound()
    {
        audioSource.clip = rocketMove;
        audioSource.loop = true;
        audioSource.Play();

    } 
    public void StopAviatorRocketSound()
    {
        audioSource.clip = rocketMove;
        audioSource.loop = false;
        audioSource.Stop();

    }
    public void PlayCardFlipSound()
    {
        audioSource.PlayOneShot(cardFlipSound);

    } 
    public void PlayBettingPopupSound()
    {
        audioSource.PlayOneShot(placeAbdStopBetPopupSound);

    }

    // Function to toggle music based on the toggle state
    public void ToggleMusic(bool isOn)
    {
        audioSourceBGMusic.mute = isOn;

        // Save the state
        PlayerPrefs.SetInt("MusicEnabled", isOn ? 1 : 0);
    }

    // Function to toggle sound based on the toggle state
    public void ToggleSound(bool isOn)
    {
        BtnClickaudioSource.mute = isOn;
        audioSource.mute = isOn;
        sound.isOn = isOn;
        // Save the state
        PlayerPrefs.SetInt("SoundEnabled", isOn ? 1 : 0);
    }

    // Functions that receive Toggle references as parameters
    public void ToggleMusicFromToggle(Toggle toggle)
    {
        ToggleMusic(toggle.isOn);
        music.isOn = toggle.isOn;
    }

    public void ToggleSoundFromToggle(Toggle toggle)
    {
        ToggleSound(toggle.isOn);
    }

    public void PlayBGMusicAviator()
    {
        audioSourceBGMusic.clip = BgbgMusicClipAviator;
        audioSourceBGMusic.Play();
    }
    public void StopBGMusicAviator()
    {
        audioSourceBGMusic.Stop();
    }
}
