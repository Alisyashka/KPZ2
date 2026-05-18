namespace Task_2
{
    internal class KiaomiNetbook : Kiaomi, Netbook
    {
        public string ModelName;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Model is " + ModelName);
            Console.WriteLine("Serial number " + DeviceType);
        }
        public KiaomiNetbook(string modelName, string deviceType)
        {
            ModelName = modelName;
            DeviceType = deviceType;
        }
    }
}
