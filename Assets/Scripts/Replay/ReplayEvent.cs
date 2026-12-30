using UnityEngine;

public enum ReplayEventType
{
    CreateRacer,
    Jump,
    Die,
    Revive,
    SetMovementMode,
    ObtainItem,
    UseItem,
    SpawnProp,
    DeleteProp,
    SetAimTarget,
    ProjectileImpact,
    PlaySound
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

public struct CreateRacerEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }

    public CharacterType characterType;
    public Vector3 position;
    public Quaternion rotation;
    public CreateRacerEvent(int eventIdIn,
                            float timestampIn,
                            int replayableIdIn,
                            CharacterType characterTypeIn,
                            Vector3 positionIn,
                            Quaternion rotationIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.CreateRacer,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
        characterType = characterTypeIn;
        position = positionIn;
        rotation = rotationIn;
    }
    public CreateRacerEvent(ref ReplayEventHeader headerIn,
                            CharacterType characterTypeIn,
                            Vector3 positionIn,
                            Quaternion rotationIn)
    {
        Header = headerIn;
        characterType = characterTypeIn;
        position = positionIn;
        rotation = rotationIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing CREATE RACER event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
        SerializationUtility.WriteInt32((int)characterType, ref buffer, ref offset);
        SerializationUtility.WriteVector3(position, ref buffer, ref offset);
        SerializationUtility.WriteQuaternion(rotation, ref buffer, ref offset);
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

public struct DieEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }
    public Vector3 momentum;
    public bool emphasizeTorso;

    public DieEvent(int eventIdIn,
                    float timestampIn,
                    int replayableIdIn,
                    Vector3 momentumIn,
                    bool emphasizeTorsoIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.Die,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
        momentum = momentumIn;
        emphasizeTorso = emphasizeTorsoIn;
    }
    public DieEvent(ref ReplayEventHeader headerIn,
                    Vector3 momentumIn,
                    bool emphasizeTorsoIn)
    {
        Header = headerIn;
        momentum = momentumIn;
        emphasizeTorso = emphasizeTorsoIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing DIE event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
        SerializationUtility.WriteVector3(momentum, ref buffer, ref offset);
        SerializationUtility.WriteBool(emphasizeTorso, ref buffer, ref offset);
    }
}

public struct ReviveEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }
    public Vector3 position;

    public ReviveEvent(int eventIdIn,
                       float timestampIn,
                       int replayableIdIn,
                       Vector3 positionIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.Revive,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
        position = positionIn;
    }
    public ReviveEvent(ref ReplayEventHeader headerIn,
                       Vector3 positionIn)
    {
        Header = headerIn;
        position = positionIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing REVIVE event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
        SerializationUtility.WriteVector3(position, ref buffer, ref offset);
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

public struct UseItemEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }
    public ItemType item;

    public UseItemEvent(int eventIdIn,
                        float timestampIn,
                        int replayableIdIn,
                        ItemType itemIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.UseItem,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
        item = itemIn;
    }
    public UseItemEvent(ref ReplayEventHeader headerIn,
                        ItemType itemIn)
    {
        Header = headerIn;
        item = itemIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing USE ITEM event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
        SerializationUtility.WriteInt32((int)item, ref buffer, ref offset);
    }
}

public struct SpawnPropEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }
    public SpawnablePropType prop;
    public Vector3 position;
    public Quaternion rotation;

    public SpawnPropEvent(int eventIdIn,
                          float timestampIn,
                          int replayableIdIn,
                          SpawnablePropType propIn,
                          Vector3 positionIn,
                          Quaternion rotationIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.SpawnProp,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
        prop = propIn;
        position = positionIn;
        rotation = rotationIn;
    }
    public SpawnPropEvent(ref ReplayEventHeader headerIn,
                          SpawnablePropType propIn,
                          Vector3 positionIn,
                          Quaternion rotationIn)
    {
        Header = headerIn;
        prop = propIn;
        position = positionIn;
        rotation = rotationIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing SPAWN PROP event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
        SerializationUtility.WriteInt32((int)prop, ref buffer, ref offset);
        SerializationUtility.WriteVector3(position, ref buffer, ref offset);
        SerializationUtility.WriteQuaternion(rotation, ref buffer, ref offset);
    }
}

public struct DeletePropEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }

    public DeletePropEvent(int eventIdIn,
                          float timestampIn,
                          int replayableIdIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.DeleteProp,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
    }
    public DeletePropEvent(ref ReplayEventHeader headerIn)
    {
        Header = headerIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing DELETE PROP event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
    }
}

public struct SetAimTargetEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }
    public int targetReplayableId;

    public SetAimTargetEvent(int eventIdIn,
                             float timestampIn,
                             int sourceReplayableIdIn,
                             int targetReplayableIdIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.SetAimTarget,
                                       eventIdIn,
                                       timestampIn,
                                       sourceReplayableIdIn);
        targetReplayableId = targetReplayableIdIn;
    }
    public SetAimTargetEvent(ref ReplayEventHeader headerIn,
                             int targetReplayableIdIn)
    {
        Header = headerIn;
        targetReplayableId = targetReplayableIdIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing SET AIM TARGET event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
        SerializationUtility.WriteInt32(targetReplayableId, ref buffer, ref offset);
    } 
}

public struct ProjectileImpactEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }

    public ProjectileImpactEvent(int eventIdIn,
                                 float timestampIn,
                                 int replayableIdIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.ProjectileImpact,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
    }
    public ProjectileImpactEvent(ref ReplayEventHeader headerIn)
    {
        Header = headerIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing PROJECTILE IMPACT event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
    }
}

public struct PlaySoundEvent : IReplayEvent
{
    public ReplayEventHeader Header { get; private set; }

    public PlaySoundEvent(int eventIdIn,
                                 float timestampIn,
                                 int replayableIdIn)
    {
        Header = new ReplayEventHeader(ReplayEventType.ProjectileImpact,
                                       eventIdIn,
                                       timestampIn,
                                       replayableIdIn);
    }
    public PlaySoundEvent(ref ReplayEventHeader headerIn)
    {
        Header = headerIn;
    }
    public void SerializeIntoBuffer(ref byte[] buffer, ref int offset)
    {
        Debug.Log("Writing PLAY SOUND event");
        Header.SerializeIntoBuffer(ref buffer, ref offset);
    }
}