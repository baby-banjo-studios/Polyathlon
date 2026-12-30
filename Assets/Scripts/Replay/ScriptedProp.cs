using UnityEngine;

public class ScriptedProp : MonoBehaviour, IReplayable
{
    protected Rigidbody rb;
    protected ReplayManager replayManager;
    public int RecordReplayId { get; set; }

    
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        replayManager = FindAnyObjectByType<ReplayManager>();
    }

    // protected virtual void OnEnable()
    // {
    //     replayManager?.RegisterReplayable(this);
    //     Debug.Log($"Registering racer {name} as replayable {RecordReplayId}");
    // }

    protected virtual void OnDisable()
    {        
        
        replayManager?.UnregisterReplayable(this);
    }

    public void LoadFrameData(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Loading prop frame data");
        transform.position = SerializationUtility.ReadVector3(ref buffer, ref offset);
        transform.rotation = SerializationUtility.ReadQuaternion(ref buffer, ref offset);
        if (rb != null)
        {
            rb.linearVelocity = SerializationUtility.ReadVector3(ref buffer, ref offset);
        }
    }

    public virtual void LoadEvent(ref IReplayEvent replayEvent)
    {
        switch (replayEvent.Header.eventType)
        {
            case ReplayEventType.DeleteProp:
                {
                    if (replayEvent.Header.replayableId == RecordReplayId)
                    {
                        Destroy(this.gameObject);
                    }
                }
                break;
        }
    }
}