using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayAudioClip(List<AudioClip> clips, float volume)
    {
        AudioSource.PlayClipAtPoint(clips[Random.Range(0, clips.Count)], GameManager.Instance.PlayerObject.transform.position);
    }
}
