public class LockDecisionService
{
    private readonly LockSettings _settings;
    private readonly PostponeService _postpone;

    public LockDecisionService(
        LockSettings settings,
        PostponeService postpone)
    {
        _settings = settings;
        _postpone = postpone;
    }

    public bool ShouldLock(
        DateTime now,
        PrayerSchedule schedule)
    {
        if (_postpone.IsPostponed(now))
            return false;

        foreach (var prayer in schedule.Prayers)
        {
            if (!_settings.EnabledPrayers.Contains(prayer.Prayer))
                continue;

            var lockTime = _settings.LockAtJamaat
                ? prayer.JamaatTime
                : prayer.StartTime;

            // lock window time depends on the prayer - will add in a bit
            if (now >= lockTime &&
                now <= lockTime.AddMinutes(5))
            {
                return true;
            }
        }

        return false;
    }
}
