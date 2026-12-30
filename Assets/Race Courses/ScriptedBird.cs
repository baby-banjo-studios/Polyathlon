using UnityEngine;

public class ScriptedBird : ScriptedProp
{
    protected AudioSource audioSource;
    public AudioClip[] birdSounds;

    protected override void Awake()
    {
        base.Awake();
        audioSource = GetComponent<AudioSource>();
    }

    public override void LoadEvent(ref IReplayEvent replayEvent)
    {
        base.LoadEvent(ref replayEvent);
        switch (replayEvent.Header.eventType)
        {
            case ReplayEventType.PlaySound:
                {
                    if (birdSounds.Length != 0)
                    {
                        int i = Random.Range(0, birdSounds.Length);
                        {
                            audioSource.clip = birdSounds[i];
                            audioSource.Play();
                        }
                    }
                }
                break;
        }
    }
}