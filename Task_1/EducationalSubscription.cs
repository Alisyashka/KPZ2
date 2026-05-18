
namespace Task_1
{
    public class EducationalSubscription : SubscriptionInterface
    {
        public SubscriptionType Type => SubscriptionType.Educational;
        public int MinimumSubscriptionPeriod => 1;
        public int MonthPrice => 8;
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
            "Sky Sports",
            "MTV Live",
            "History Channel",
            "Paramount Network",
            "AMC",
            "Nickelodeon",
            "Bloomberg TV",
            "Travel Channel"
        };
        public SubscriptionType GetInfoAboutSubscybeRank()
        {
            return this.Type;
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

        public EducationalSubscription()
        {
            StartDayOfSubscribe = DateOnly.FromDateTime(DateTime.Now);
        }
    }
}
