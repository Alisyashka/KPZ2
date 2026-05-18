namespace Task_2
{
    internal class IProneLapTop : IProne, LapTop
    {
        public string Brand;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Model is " + Brand);
            Console.WriteLine("Serial number " + DeviceType);
        }
        public IProneLapTop(string brand, string deviceType)
        {
            Brand = brand;
            DeviceType = deviceType;
        }
    }
}
