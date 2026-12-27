using UnityEngine;

public enum ReplayEventType
{
    Jump,
    Die,
    Revive,
    SetMovementMode,
    ObtainItem,
    UseItem,
}

public interface IReplayEvent
{
    ReplayEventHeader Header { get; }
    void SerializeIntoBuffer(ref byte[] buffer, ref int offset);
}

public struct ReplayEventHeader
{
    public ReplayEventType eventType;
    public int eventId;
    public float timestamp;
    public int replayableId;

    public ReplayEventHeader(ReplayEventType eventTypeIn,
                             int eventIdIn,
                             float timestampIn,
                             int replayableIdIn)
    {
        eventType = eventTypeIn;
        eventId = eventIdIn;
        timestamp = timestampIn;
        replayableId = replayableIdIn;
    }

    public ReplayEventHeader(ref byte[] buffer, ref int offset)
    {
        eventType = (ReplayEventType)SerializationUtility.ReadInt32(ref buffer, ref offset);
        eventId = SerializationUtility.ReadInt32(ref buffer, ref offset);
        timestamp = SerializationUtility.ReadFloat32(ref buffer, ref offset);
        replayableId = SerializationUtility.ReadInt32(ref buffer, ref offset);
    }

    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        SerializationUtility.WriteInt32((int)eventType, ref buffer, ref offset);
        SerializationUtility.WriteInt32(eventId, ref buffer, ref offset);
        SerializationUtility.WriteFloat32(timestamp, ref buffer, ref offset);
        SerializationUtility.WriteInt32(replayableId, ref buffer, ref offset);
    }
}

public struct JumpEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }

    public JumpEvent(int eventIdIn,
                     float timestampIn,
                     int replayableIdIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.Jump,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
    }
    public JumpEvent(ref ReplayEventHeader headerIn)
    {
        Header = headerIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing JUMP event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
    }
}

public struct SetMovementModeEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }
    public Movement.Mode movementMode;

    public SetMovementModeEvent(int eventIdIn,
                                float timestampIn,
                                int replayableIdIn,
                                Movement.Mode movementModeIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.SetMovementMode,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
        movementMode = movementModeIn;
    }
    public SetMovementModeEvent(ref ReplayEventHeader headerIn,
                                Movement.Mode movementModeIn)
    {
        Header = headerIn;
        movementMode = movementModeIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing SET MOVEMEMNT MODE event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
        SerializationUtility.WriteInt32((int)movementMode, ref buffer, ref offset);
    }
}