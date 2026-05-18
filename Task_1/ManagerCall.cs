
namespace Task_1
{
    internal class ManagerCall : IPlatform
    {
        private readonly SubscriptionFactoryInterface _factory;

        public ManagerCall(SubscriptionFactoryInterface factory)
        {
            _factory = factory;
        }

        public void BuySubscription(SubscriptionType type)
        {
            var subscription = _factory.CreateSubscription(type);

            Console.WriteLine("Info:");
            Console.WriteLine("Day of start subscribe: " + subscription.StartDayOfSubscribe);
            Console.WriteLine("Chenel list: "); subscription.GetChenelList();
            Console.WriteLine("Your type of subscribe: " + subscription.GetInfoAboutSubscybeRank());
            Console.WriteLine("Days left until the end of subscription: " + subscription.GetDaysUntilTheEndOfSubscription());

        }
    }
}
