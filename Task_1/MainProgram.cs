using System;
using System.Runtime.Intrinsics.X86;

namespace Task_1
{
    public enum SubscriptionType
    {
        Domestic,
        Educational,
        Premium
    }
    public enum PlatformType
    {
        Mobile,
        Site,
        Manager
    }
    public class MainProgram
    {
        public static void Main(string[] args)
        {
            var subscriptionFactory = new SubscriptionFactory();

            Console.WriteLine("Enter platform (Mobile, Site, Manager):");
            string inputPlatform = Console.ReadLine();

            if (!Enum.TryParse<PlatformType>(inputPlatform, true, out var platformType))
            {
                Console.WriteLine("Invalid platform type!");
                return;
            }

            IPlatform platform =
        PlatformFactory.CreatePlatform(platformType, subscriptionFactory);

            Console.WriteLine("Enter subscription type (Domestic, Educational, Premium):");
            string inputSub = Console.ReadLine();

            if (!Enum.TryParse<SubscriptionType>(inputSub, true, out var subType))
            {
                Console.WriteLine("Invalid subscription type!");
                return;
            }

            platform.BuySubscription(subType);
        }

    }
    
}