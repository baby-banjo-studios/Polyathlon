using UnityEngine;

public class RecordableProp : MonoBehaviour, IRecordable
{
    private Rigidbody rb;
    [SerializeField]
    private SpawnablePropType spawnablePropType;
    private RaceDataRecorder raceDataRecorder;
    public int RecordReplayId { get; private set; }


    
    private void Awake()
    {        
        rb = GetComponent<Rigidbody>();
        raceDataRecorder = FindAnyObjectByType<RaceDataRecorder>();
    }

    private void OnEnable()
    {
        if (raceDataRecorder != null && RecordReplayId == 0)
        {
            RecordReplayId = raceDataRecorder.RegisterRecordable(this);
            raceDataRecorder.RecordEventData(new SpawnPropEvent(0,
                                                                Time.time,
                                                                RecordReplayId,
                                                                spawnablePropType,
                                                                transform.position,
                                                                transform.rotation));
            Debug.Log($"Registering prop {name} as replayable {RecordReplayId}");
        }
    }

    private void OnDisable()
    {        
        if (raceDataRecorder != null && RecordReplayId != 0)
        {
            
            raceDataRecorder.RecordEventData(new DeletePropEvent(0,
                                                                Time.time,
                                                                RecordReplayId));
            raceDataRecorder.UnregisterRecordable(this);
        }
    }
    
    public void RecordFrameData(ref byte[] buffer, ref int offset)
    {
        //Debug.Log("Recording prop frame data");
        SerializationUtility.WriteInt32(RecordReplayId, ref buffer, ref offset);
        SerializationUtility.WriteVector3(transform.position, ref buffer, ref offset);
        SerializationUtility.WriteQuaternion(transform.rotation, ref buffer, ref offset);
        if (rb != null)
        {
            SerializationUtility.WriteVector3(rb.linearVelocity, ref buffer, ref offset);
        }
    }

}