namespace Task_2
{
    internal class IProneNetbook : IProne, Netbook
    {
        public string Brand;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Model is " + Brand);
            Console.WriteLine("Serial number " + DeviceType);
        }
        public IProneNetbook(string brand, string deviceType) 
        {
            Brand = brand;
            DeviceType = deviceType;
        }
    }
}
