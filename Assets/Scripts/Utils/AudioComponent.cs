using System.Collections;
using UnityEngine;

public class AudioComponent
{
    public AudioSource audioSource;
    public AudioComponent(AudioSource audioSource){
        this.audioSource = audioSource;
    }
    ~AudioComponent(){}

    internal void PlayOneShot(AudioClip audioClip){
        if (audioSource.isPlaying){
            // Debug.Log("AAAAAAAAAAAAAAAA ");
            audioSource.Stop();
            audioSource.loop = false;
        }
        audioSource.PlayOneShot(audioClip);
    }

    internal delegate void audioPoling();
    internal IEnumerator AudioChecking ( audioPoling callback) {
        while(true) {
            yield return new WaitForFixedUpdate();
            if (!audioSource.isPlaying) {
                callback();
                break;
            }
        }
    }

    internal void Stop(){
        if (audioSource.isPlaying) {
            audioSource.Stop();
            audioSource.loop = false;
        }
    }

    internal void PlayLoop(){
        // if (!audioSource.isPlaying) {
        //     audioSource.Stop();
        //     audioSource.loop = true;
        //     audioSource.Play();
        // }
        audioSource.Stop();
        audioSource.loop = true;
        audioSource.Play();
    }
    internal void SetVolume(float _volume){
        audioSource.volume = _volume;
    }
    internal bool isPlaying(){
        return audioSource.isPlaying;
    }
    internal void Pause(){
        audioSource.Pause();
    }
}
