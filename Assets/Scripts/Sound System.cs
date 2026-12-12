using UnityEngine;

public class SoundSystem : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // basically,I am just going to make a sound system that uses animation events in the Player Animator and make sure to play a sound whenever the event happen to the player foot making contact or something like that
    // This function can just be for Unity walking or running event.

    [Header("Components")]
    AudioSource audioSource;


    [Header("Settings")]
    public AudioClip[] footstepSounds;
    public AudioClip[] runningSounds;
 
    //
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void Running()
    {
        PlayRandomClips(runningSounds);
    }
    // Update is called once per frame
    public void Walking()
    {
        PlayRandomClips(footstepSounds);
    }

    // This is bascially a randomise for random clips that looks through the array and searchs for random indexs at every function call above
    // if no clips then it simply returns
    private void PlayRandomClips(AudioClip[] clips)
    {
        if (audioSource == null || clips == null || clips.Length == 0)
            return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;


        if (!audioSource.isPlaying)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }

    }
}
