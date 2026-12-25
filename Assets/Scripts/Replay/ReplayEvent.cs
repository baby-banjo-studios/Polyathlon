using UnityEngine;

public enum ReplayEventType
{
    Jump,
    Die,
    Revive
}
public struct ReplayEvent
{
    public ReplayEventType eventType;
    public int eventId;
    public float timestamp;
    public int playerId;
    public Vector3 position;
    public Quaternion rotation;

    public ReplayEvent(ReplayEventType eventTypeIn,
                       int eventIdIn,
                       float timestampIn,
                       int playerIdIn,
                       Vector3 positionIn,
                       Quaternion rotationIn)
    {
        eventType = eventTypeIn;
        eventId = eventIdIn;
        timestamp = timestampIn;
        playerId = playerIdIn;
        position = positionIn;
        rotation = rotationIn;
    }

    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        SerializationUtility.WriteInt32((int)eventType, ref buffer, ref offset);
        SerializationUtility.WriteInt32(eventId, ref buffer, ref offset);
        SerializationUtility.WriteFloat32(timestamp, ref buffer, ref offset);
        SerializationUtility.WriteInt32(playerId, ref buffer, ref offset);
        SerializationUtility.WriteVector3(position, ref buffer, ref offset);
        SerializationUtility.WriteQuaternion(rotation, ref buffer, ref offset);
    }
}