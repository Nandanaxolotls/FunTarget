using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicSetting : MonoBehaviour
{
    public Toggle music;
    public Toggle sound;

    void OnEnable()
    {
        music.isOn = PlayerPrefs.GetInt("MusicEnabled") == 1 ? true : false;
        sound.isOn= PlayerPrefs.GetInt("SoundEnabled")==1 ? true : false;
    }

    public void ToggleMusicFromToggle(Toggle toggle)
    {
       SoundManager.instance.ToggleMusic(toggle.isOn);
        music.isOn = toggle.isOn;
    }

    public void ToggleSoundFromToggle(Toggle toggle)
    {
        SoundManager.instance.ToggleSound(toggle.isOn);
    }
}
