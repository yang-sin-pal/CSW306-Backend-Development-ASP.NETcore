namespace LibraryManagement.Services
{
    public class SystemDateTimeService : IDateTimeService
    {
        public DateTime Now
        {
            get { return DateTime.Now; }
        }
    }
}
