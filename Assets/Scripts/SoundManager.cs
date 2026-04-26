using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{

    public static SoundManager Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip buttonHoverSound;
    public AudioClip buttonSelectedSound;
    public AudioClip gamePausedSound;
    public AudioClip gameUnpausedSound;
    public AudioClip jumpSound;
    public AudioClip hitSound;
    public AudioClip switchSound;
    public AudioClip actionRequiredSound;
    public AudioClip commandPlacedSound;
    public AudioClip startSound;
    public AudioClip resetSound;
    public AudioClip deathSound;
    public AudioClip portalSound;
  


    private void Awake()
    {
        if (sfxSource != null)
        {
            sfxSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        }

       

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public void SetVolume(float newVolume)
    {
        float clampedVolume = Mathf.Clamp01(newVolume);

        if (sfxSource != null)
        {
            sfxSource.volume = clampedVolume;
        }

       
    }


    public float GetVolume()
    {
        return sfxSource != null ? sfxSource.volume : 1f;
    }


    public void PlayButtonHoverSound()
    {
        if (buttonHoverSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(buttonHoverSound);
    }
    public void PlayButtonSelectedSound()
    {
        if (buttonSelectedSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(buttonSelectedSound);
    } 
    public void PlayGamePausedSound()
    {
        if (gamePausedSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(gamePausedSound);
    }
    public void PlayGameUnpausedSound()
    {
        if (gameUnpausedSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(gameUnpausedSound);
    } 
    public void PlayJumpSound()
    {
        if (jumpSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(jumpSound);
    } 
    public void PlayHitSound()
    {
        if (hitSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(hitSound);
    }  
   
    public void PlaySwitchSound()
    {
        if (switchSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(switchSound);
    }public void PlayActionRequiredSoundSound()
    {
        if (actionRequiredSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(actionRequiredSound);
    }public void PlayCommandPlacedSoundSound()
    {
        if (commandPlacedSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(commandPlacedSound);
    }public void PlayStartSound()
    {
        if (startSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(startSound);
    }public void PlayResetSound()
    {
        if (resetSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(resetSound);
    }
    public void PlayDeathSound()
    {
        if (deathSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(deathSound);
    }
    public void PlayPortalSound()
    {
        if (portalSound == null)
        {
            return;
        }

        if (sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

        sfxSource.PlayOneShot(portalSound);
    }


   

    
 

    

}
