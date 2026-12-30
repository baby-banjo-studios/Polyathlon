using UnityEngine;

public class ScriptedLaser : ScriptedProp
{
    private Transform laserChild;

    protected override void Awake()
    {
        base.Awake();
        laserChild = transform.GetChild(0);
    }

    public override void LoadEvent(ref IReplayEvent replayEvent)
    {
        base.LoadEvent(ref replayEvent);

        switch (replayEvent.Header.eventType)
        {
            case ReplayEventType.ProjectileImpact:
                {
                    Destroy(laserChild.gameObject);
                }
                break;
        }
    }
}