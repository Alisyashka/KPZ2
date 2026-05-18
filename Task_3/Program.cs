namespace Task_3
{
    public class MainProgram
    {
        static void UseAuthenticator()
        {
            Authenticator.GetInstance();
        }
        internal static void Main()
        {
            Authenticator.GetInstance();
            Authenticator.GetInstance();

            Thread t1 = new Thread(UseAuthenticator);
            Thread t2 = new Thread(UseAuthenticator);

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();
        }
    }
}