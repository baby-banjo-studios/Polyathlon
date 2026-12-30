using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.Search;
using UnityEngine;

public class ReplayManager : MonoBehaviour
{
    public ReplayRecording dataFile;
    public LootTable itemLookup;
    public CharacterList characterList;
    public List<GameObject> spawnables;

    private Dictionary<int, IReplayable> replayableLookup = new Dictionary<int, IReplayable>();

    private BinaryReader reader;
    private byte[] readBuffer;
    private int readIndex;

    private static ReplayManager instance;
    public static bool IsReplay { get => instance != null; }

    //DEBUG ONLY
    public string filename;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        readBuffer = new byte[65536];
        reader = null;
    }

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {
        string basePath;
#if UNITY_EDITOR
        basePath = Application.dataPath;
#else
        basePath = Application.persistentDataPath;
#endif
        OpenFile(string.Format("{0}/Recordings/{1}.bin", basePath, filename));
    }

    private void OnDestroy()
    {
        CloseFile();
        instance = null;
    }

//     protected virtual string GenerateFilename(DateTime dt)
//     {
//         string basePath;
// #if UNITY_EDITOR
//         basePath = Application.dataPath;
// #else
//         basePath = Application.persistentDataPath;
// #endif
//         return string.Format("{0}/Recordings/recording_{1}.bin", Application.dataPath, dt.ToString("yyyyMMddHHmmssfff"));
//     }

    public bool OpenFile(string filepath)
    {
        try
        {
            FileStream fs = new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.Read);
            reader = new BinaryReader(fs);
        }
        catch (Exception e)
        {
            Debug.LogError(e.ToString());
            return false;
        }
        return true;
    }

    public void CloseFile()
    {
        reader?.Dispose();
        reader = null;
    }

    private void FixedUpdate()
    {
        if (reader != null)
        {   
            if (!RaceManager.IsPaused && !RaceManager.IsPhotoMode)
            {
                // read all events
                readIndex = 0;
                int eventLength = reader.ReadInt32();
                reader.Read(readBuffer, 0, eventLength);
                while (readIndex < eventLength)
                {
                    IReplayEvent replayEvent = ReadReplayEventFromBuffer(ref readBuffer, ref readIndex);
                    if (replayEvent == null)
                    {
                        Debug.LogError("Failed to read event");
                        continue;
                    }
                    // spawn prop - does not act on an existing replayable
                    if (replayEvent.Header.eventType == ReplayEventType.SpawnProp)
                    {
                        SpawnReplayable((SpawnPropEvent)replayEvent);
                    }
                    else if (replayEvent.Header.eventType == ReplayEventType.DeleteProp)
                    {
                        DeleteProp((DeletePropEvent)replayEvent);
                    }
                    else if (replayEvent.Header.eventType == ReplayEventType.CreateRacer)
                    {
                        SpawnRacer((CreateRacerEvent)replayEvent);
                    }
                    // everything else - modifies an existing replayable
                    else if (replayEvent != null && replayableLookup.TryGetValue(replayEvent.Header.replayableId, out IReplayable replayable))
                    {
                        replayable.LoadEvent(ref replayEvent);
                    }
                }

                // record all racers
                readIndex = 0;

                int frameCount = reader.ReadInt32();
                int frameLength = reader.ReadInt32();
                reader.Read(readBuffer, 0, frameLength);

                while (readIndex < frameLength)
                {
                    int replayableId = SerializationUtility.ReadInt32(ref readBuffer, ref readIndex);
                    if (replayableLookup.TryGetValue(replayableId, out IReplayable replayable))
                    {
                        replayable.LoadFrameData(ref readBuffer, ref readIndex);
                    }
                }
            }
        }
    }  

    public static void RegisterReplayable(IReplayable replayableToAdd)
    {
        if (instance != null)
        {
            instance.replayableLookup.Add(replayableToAdd.RecordReplayId, replayableToAdd);
        }
    }

    public static void UnregisterReplayable(IReplayable replayableToDelete)
    {
        if (instance != null)
        {
            instance.replayableLookup.Remove(replayableToDelete.RecordReplayId);
        }
    }

    private IReplayEvent ReadReplayEventFromBuffer(ref byte[] buffer, ref int offset)
    {
        ReplayEventHeader header = new ReplayEventHeader(ref buffer, ref offset);
        switch (header.eventType)
        {
            case ReplayEventType.CreateRacer:
                {
                    return new CreateRacerEvent(ref header,
                                                (CharacterType)SerializationUtility.ReadInt32(ref buffer, ref offset),
                                                SerializationUtility.ReadVector3(ref buffer, ref offset),
                                                SerializationUtility.ReadQuaternion(ref buffer, ref offset));
                }
            case ReplayEventType.Jump:
                {
                    return new JumpEvent(ref header);
                }
            case ReplayEventType.Die:
                {
                    return new DieEvent(ref header,
                                        SerializationUtility.ReadVector3(ref buffer, ref offset),
                                        SerializationUtility.ReadBool(ref buffer, ref offset));
                }
            case ReplayEventType.Revive:
                {
                    return new ReviveEvent(ref header,
                                           SerializationUtility.ReadVector3(ref buffer, ref offset));
                }
            case ReplayEventType.SetMovementMode:
                {
                    return new SetMovementModeEvent(ref header,
                                                    (Movement.Mode)SerializationUtility.ReadInt32(ref buffer, ref offset)); 
                }
            case ReplayEventType.UseItem:
                {
                    return new UseItemEvent(ref header,
                                            (ItemType)SerializationUtility.ReadInt32(ref buffer, ref offset)); 
                }
            case ReplayEventType.SpawnProp:
                {
                    return new SpawnPropEvent(ref header,
                                              (SpawnablePropType)SerializationUtility.ReadInt32(ref buffer, ref offset),
                                              SerializationUtility.ReadVector3(ref buffer, ref offset),
                                              SerializationUtility.ReadQuaternion(ref buffer, ref offset)); 
                }
            case ReplayEventType.DeleteProp:
                {
                    return new DeletePropEvent(ref header); 
                }
            case ReplayEventType.SetAimTarget:
                {
                    return new SetAimTargetEvent(ref header,
                                                 SerializationUtility.ReadInt32(ref buffer, ref offset)); 
                }
            case ReplayEventType.ProjectileImpact:
                {
                    return new ProjectileImpactEvent(ref header); 
                }
            case ReplayEventType.PlaySound:
                {
                    return new PlaySoundEvent(ref header); 
                }
        }
        return null;
    }

    public static ItemRegistry GetItemRegistryByType(ItemType itemType)
    {
        if (instance != null)
        {
            foreach (ItemRegistry reg in instance.itemLookup.GetAllItems())
            {
                if (reg.itemPrefab.ItemType == itemType)
                {
                    return reg;
                }
            }
        }
        return null;
    }

    public static IReplayable GetReplayableById(int replayId)
    {
        if (instance != null && instance.replayableLookup.TryGetValue(replayId, out IReplayable replayable))
        {
            return replayable;
        }
        return null;
    }

    private void SpawnRacer(CreateRacerEvent createRacerEvent)
    {
        foreach (CharacterRegistry reg in characterList.GetCharacters())
        {
            if (reg.characterType == createRacerEvent.characterType)
            {
                GameObject spawnedCharObj = Instantiate(reg.scriptedObj);
                if (spawnedCharObj.TryGetComponent(out ScriptedRacer scriptedRacer))
                {
                    scriptedRacer.RecordReplayId = createRacerEvent.Header.replayableId;
                    RegisterReplayable(scriptedRacer);
                    Debug.Log($"Registering racer {spawnedCharObj.name} as replayable {scriptedRacer.RecordReplayId}");
                }
            }
        }
    }

    private void SpawnReplayable(SpawnPropEvent spawnPropEvent)
    {
        Debug.Log("Loading SPAWN PROP event");
        int propIndex = (int)spawnPropEvent.prop;
        if (propIndex >= 0 && propIndex < spawnables.Count)
        {
            GameObject spawnedPropObj = Instantiate(spawnables[propIndex], spawnPropEvent.position, spawnPropEvent.rotation);
            if (spawnedPropObj.TryGetComponent(out ScriptedProp scriptedProp))
            {
                scriptedProp.RecordReplayId = spawnPropEvent.Header.replayableId;
                RegisterReplayable(scriptedProp);
                Debug.Log($"Registering prop {spawnedPropObj.name} as replayable {scriptedProp.RecordReplayId}");
            }
        }
    }

    private void DeleteProp(DeletePropEvent deletePropEvent)
    {
        Debug.Log("Loading DELETE PROP event");
        if (replayableLookup.TryGetValue(deletePropEvent.Header.replayableId, out IReplayable replayable))
        {
            if (replayable is MonoBehaviour mb)
            {
                Destroy(mb.gameObject);
                Debug.Log($"Deleting replayable {deletePropEvent.Header.replayableId}");
            }
        }
    }
}