
namespace Task_1
{
    public class DomesticSubscription : SubscriptionInterface
    {
        public SubscriptionType Type => SubscriptionType.Domestic;
        public int MinimumSubscriptionPeriod => 1;
        public int MonthPrice => 6;
        public DateOnly? StartDayOfSubscribe { get; }
        public List<string> Chenels { get; } = new List<string>
        {
            "HBO",
            "Netflix Originals",
            "National Geographic",
            "Discovery Channel",
            "BBC World News",
            "CNN International",
            "Eurosport",
            "Animal Planet",
            "FOX",
            "Cartoon Network",
        };
        public SubscriptionType GetInfoAboutSubscybeRank()
        {
            return Type;
        }
        public int GetDaysUntilTheEndOfSubscription()
        {
            if (!StartDayOfSubscribe.HasValue) return 0;

            var endDate = StartDayOfSubscribe.Value.AddMonths(MinimumSubscriptionPeriod);
            int daysLeft = (endDate.ToDateTime(new TimeOnly()) - DateTime.Now).Days;

            return Math.Max(daysLeft, 0); 
        }
        public void GetChenelList()
        {
            foreach (var chenel in Chenels)
            {
                Console.WriteLine(chenel);
            }
        }

        public DomesticSubscription()
        {
            StartDayOfSubscribe = DateOnly.FromDateTime(DateTime.Now);
        }
    }
}
