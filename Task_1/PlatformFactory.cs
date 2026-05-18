namespace Task_1
{
    internal class PlatformFactory
    {
        public static IPlatform CreatePlatform(
            PlatformType type,
            SubscriptionFactoryInterface subscriptionFactory)
        {
            return type switch
            {
                PlatformType.Mobile => new MobileApp(subscriptionFactory),
                PlatformType.Site => new WebSite(subscriptionFactory),
                PlatformType.Manager => new ManagerCall(subscriptionFactory),
                _ => throw new ArgumentException("Invalid platform type")
            };
        }
    }
}
