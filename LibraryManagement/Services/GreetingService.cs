namespace LibraryManagement.Services
{
    public class GreetingService : IGreetingService
    {
        private readonly IDateTimeService _dateTimeService;
        public GreetingService(IDateTimeService dateTimeService)
        { 
            _dateTimeService = dateTimeService;
        }

        public string GetGreeting()
        {
            var hour = _dateTimeService.Now.Hour;

            if (hour < 12)
            {
                return "Good morning";
            }
            else if (hour < 18)
            {
                return "Good afternoon";
            }
            else
            {
                return "Good evening";
            }
        }
    }
}
