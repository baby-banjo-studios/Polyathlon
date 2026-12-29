using UnityEngine;

public class ScriptedPropelon : ScriptedProp
{
    public PropellerRotate propeller;

    public override void LoadEvent(ref IReplayEvent replayEvent)
    {
        base.LoadEvent(ref replayEvent);

        switch (replayEvent.Header.eventType)
        {
            case ReplayEventType.ProjectileImpact:
                {
                    propeller.WindDown();
                }
                break;
        }
    }
}