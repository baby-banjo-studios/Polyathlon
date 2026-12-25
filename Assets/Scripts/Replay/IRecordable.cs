public interface IRecordable
{
    int RecordReplayId { get; }
    void RecordFrameData(ref byte[] buffer, ref int offset);
}