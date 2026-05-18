using System.Numerics;
using System.Collections.Generic;

namespace Task_1
{
    public interface SubscriptionInterface
    {
        
        int MinimumSubscriptionPeriod {  get; }
        DateOnly? StartDayOfSubscribe {  get; }
        int MonthPrice {  get; }
        List<string> Chenels {  get; }
        SubscriptionType GetInfoAboutSubscybeRank();
        int GetDaysUntilTheEndOfSubscription();
        void GetChenelList();
    }
}
