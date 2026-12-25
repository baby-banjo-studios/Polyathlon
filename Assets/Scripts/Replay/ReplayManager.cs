using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.Search;
using UnityEngine;

public class ReplayManager : MonoBehaviour
{
    public ReplayRecording dataFile;

    private Dictionary<int, IReplayable> replayableLookup = new Dictionary<int, IReplayable>();

    private BinaryReader reader;
    private byte[] readBuffer;
    private int readIndex;

    //DEBUG ONLY
    public string filename;
    
    private void Awake()
    {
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

                readIndex = 0;
                int eventLength = reader.ReadInt32();
                reader.Read(readBuffer, 0, eventLength);
                while (readIndex < eventLength)
                {
                    ReplayEvent replayEvent = new ReplayEvent((ReplayEventType)SerializationUtility.ReadInt32(ref readBuffer, ref readIndex),
                                                              SerializationUtility.ReadInt32(ref readBuffer, ref readIndex),
                                                              SerializationUtility.ReadFloat32(ref readBuffer, ref readIndex),
                                                              SerializationUtility.ReadInt32(ref readBuffer, ref readIndex),
                                                              SerializationUtility.ReadVector3(ref readBuffer, ref readIndex),
                                                              SerializationUtility.ReadQuaternion(ref readBuffer, ref readIndex));
                    if (replayableLookup.TryGetValue(replayEvent.playerId, out IReplayable replayable))
                    {
                        replayable.LoadEvent(ref replayEvent);
                    }
                }
            }
        }
    }  

    public void RegisterReplayable(IReplayable replayableToAdd)
    {
        replayableLookup.Add(replayableToAdd.RecordReplayId, replayableToAdd);
    }

    public void UnregisterReplayable(IReplayable replayableToDelete)
    {
        replayableLookup.Remove(replayableToDelete.RecordReplayId);
    }
}