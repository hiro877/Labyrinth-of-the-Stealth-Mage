using UnityEngine;

public enum TileLineMoveSwitchSeType
{
    Beep,
    Move
}

public class SwitchManager : MonoBehaviour
{
    public static SwitchManager instance;

    [SerializeField] private AudioClip tileLineMoveSwitchBeepSound;
    [SerializeField] private AudioClip tileLineMoveSwitchMoveSound;
    [SerializeField] private AudioSource tileLineMoveSwitchAudioSource;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            return;
        }

        Destroy(gameObject);
    }

    public void PlayTileLineMoveSwitchSe(TileLineMoveSwitchSeType seType)
    {
        AudioClip clip = GetTileLineMoveSwitchClip(seType);
        if (clip == null)
        {
            return;
        }

        AudioSource audioSource = GetTileLineMoveSwitchAudioSource();
        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }

    private AudioClip GetTileLineMoveSwitchClip(TileLineMoveSwitchSeType seType)
    {
        switch (seType)
        {
            case TileLineMoveSwitchSeType.Beep:
                return tileLineMoveSwitchBeepSound;
            case TileLineMoveSwitchSeType.Move:
                return tileLineMoveSwitchMoveSound;
            default:
                return null;
        }
    }

    private AudioSource GetTileLineMoveSwitchAudioSource()
    {
        if (tileLineMoveSwitchAudioSource != null)
        {
            return tileLineMoveSwitchAudioSource;
        }

        tileLineMoveSwitchAudioSource = gameObject.AddComponent<AudioSource>();
        tileLineMoveSwitchAudioSource.playOnAwake = false;
        tileLineMoveSwitchAudioSource.spatialBlend = 0f;
        return tileLineMoveSwitchAudioSource;
    }
}
