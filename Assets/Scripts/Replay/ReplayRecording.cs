using System.Collections.Generic;
public class ReplayRecording
{
    public RaceMetadata metadata;
    public List<RacerSnapshot> snapshots;
    public List<ReplayEvent> events;
}