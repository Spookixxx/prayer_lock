public interface IPrayerTimeProvider
{
    Task<PrayerSchedule> GetScheduleAsync(DateTime date);
}

// Will have the API service that syncs with a specified masjid