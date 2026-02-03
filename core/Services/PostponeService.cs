public class PostponeService
{
    private DateTime? _postponedUntil;

    public void Postpone(TimeSpan duration) // set by user  
    {
        _postponedUntil = DateTime.Now.Add(duration);
    }

    public bool IsPostponed(DateTime now) =>
        _postponedUntil.HasValue && now < _postponedUntil;

    public void Clear() => _postponedUntil = null;
}
