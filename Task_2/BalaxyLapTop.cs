namespace Task_2
{
    internal class BalaxyLapTop : Balaxy , LapTop
    {
        public string Brand;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Brand " + Brand);
            Console.WriteLine("DeviceType" + DeviceType);
        }
        public BalaxyLapTop(string brand, string deviseType)
        {
            Brand = brand;
            DeviceType = deviseType;
        }
    }
}
