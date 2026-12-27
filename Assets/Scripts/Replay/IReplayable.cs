public interface IReplayable
{
    int RecordReplayId { get; }
    void LoadFrameData(ref byte[] buffer, ref int offset);
    void LoadEvent(ref IReplayEvent replayEvent);
}