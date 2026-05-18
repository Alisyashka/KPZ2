namespace Task_3
{
    internal sealed class Authenticator
    {
        private static Authenticator instance;
        private static readonly object locker = new object();

        private Authenticator()
        {
        }

        public static Authenticator GetInstance()
        {
            lock (locker)
            {
                if (instance == null)
                {
                    Console.WriteLine("Create new object");
                    instance = new Authenticator();
                }
                return instance;
            }
        }
    }
}