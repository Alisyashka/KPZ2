namespace Task_1
{
    internal class SubscriptionFactory : SubscriptionFactoryInterface
    {
        public SubscriptionInterface CreateSubscription(SubscriptionType type)
        {
            switch (type)
            {
                case SubscriptionType.Domestic:
                    return new DomesticSubscription();

                case SubscriptionType.Educational:
                    return new EducationalSubscription();

                case SubscriptionType.Premium:
                    return new PremiumSubscription();

                default:
                    throw new ArgumentException("Invalid subscription type");
            }
        }
    }
}