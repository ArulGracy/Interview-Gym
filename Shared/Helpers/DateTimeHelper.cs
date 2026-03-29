namespace ProIdentity.Shared.Helpers
{
    public static class DateTimeHelper
    {
        public static DateTime GetUtcNow()
        {
            return DateTime.UtcNow;
        }

        public static DateTime ToLocal(DateTime utcDate)
        {
            return utcDate.ToLocalTime();
        }
    }
}
