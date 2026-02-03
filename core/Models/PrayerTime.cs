public class PrayerTime
{
    public Prayer Prayer { get; }
    public DateTime StartTime { get; }
    public DateTime JamaatTime { get; }

    public PrayerTime(Prayer prayer, DateTime start, DateTime jamaat)
    {
        Prayer = prayer;
        StartTime = start;
        JamaatTime = jamaat;
    }
}
