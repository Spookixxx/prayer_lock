public class PrayerSchedule
{
    public DateTime Date { get; }
    public IReadOnlyList<prayer_time> Prayers { get; }

    public PrayerSchedule(DateTime date, IEnumerable<PrayerTime> prayers)
    {
        Date = date.Date;
        Prayers = prayers.ToList();
    }

    public PrayerTime? GetPrayer(Prayer prayer) =>
        Prayers.FirstOrDefault(p => p.Prayer == prayer);
}
