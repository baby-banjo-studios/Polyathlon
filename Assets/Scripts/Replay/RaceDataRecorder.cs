using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AI;

public class RaceDataRecorder : MonoBehaviour
{
    public ReplayRecording dataFile;

    private List<IRecordable> recordables = new List<IRecordable>();

    private BinaryWriter writer;
    private byte[] frameDataBuffer;
    private byte[] eventDataBuffer;
    private int frameBufferIndex;
    private int eventBufferIndex;
    private Int32 frameCount;

    private Int32 nextReplayId = 1;

    private static RaceDataRecorder instance;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        frameCount = 0;
        frameDataBuffer = new byte[65536];
        eventDataBuffer = new byte[65536];
        writer = null;
    }

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {
        OpenFile(GenerateFilename(DateTime.Now));
    }

    private void OnDestroy()
    {
        CloseFile();
        instance = null;
    }

    protected virtual string GenerateFilename(DateTime dt)
    {
        string basePath;
#if UNITY_EDITOR
        basePath = Application.dataPath;
#else
        basePath = Application.persistentDataPath;
#endif
        return string.Format("{0}/Recordings/recording_{1}.bin", Application.dataPath, dt.ToString("yyyyMMddHHmmssfff"));
    }

    public bool OpenFile(string filepath)
    {
        try
        {
            FileStream fs = new FileStream(filepath, FileMode.Create, FileAccess.Write, FileShare.None);
            writer = new BinaryWriter(fs);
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
        writer?.Dispose();
        writer = null;
    }

    private void FixedUpdate()
    {
        if (writer != null)
        {   
            if (!RaceManager.IsPaused && !RaceManager.IsPhotoMode)
            {

                // first process all event data pushed from this frame
                // buffer should already be processed
                writer.Write(eventBufferIndex);
                writer.Write(eventDataBuffer, 0, eventBufferIndex);
                eventBufferIndex = 0;

                // now poll all racers for frame data
                frameBufferIndex = 0;
                foreach (IRecordable recordable in recordables)
                {
                    recordable.RecordFrameData(ref frameDataBuffer, ref frameBufferIndex);
                }
                writer.Write(frameCount);                        // frame counter, might be unnecessary
                writer.Write(frameBufferIndex);                  // length of frame in bytes (excluding counter and length)
                writer.Write(frameDataBuffer, 0, frameBufferIndex); // frame data
                
                frameCount++;

                
            }
        }
    }  

    public static int RegisterRecordable(IRecordable recordableToAdd)
    {
        if (instance != null)
        {
            instance.recordables.Add(recordableToAdd);
            return instance.nextReplayId++;
        }
        return 0;
    }

    public static void UnregisterRecordable(IRecordable recordableToDelete)
    {
        if (instance != null)
        {
            instance.recordables.Remove(recordableToDelete);
        }
    }

    public static void RecordEventData(IReplayEvent replayEvent)
    {
        if (instance != null)
        {
           replayEvent.SerializeIntoBuffer(ref instance.eventDataBuffer, ref instance.eventBufferIndex);
        }
    }
}