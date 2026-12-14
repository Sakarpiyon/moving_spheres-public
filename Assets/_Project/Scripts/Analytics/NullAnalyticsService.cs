namespace MovingShpheres.Analytics
{
    public sealed class NullAnalyticsService : IAnalyticsService
    {
        public void TrackEvent(string eventName)
        {
        }
    }
}

