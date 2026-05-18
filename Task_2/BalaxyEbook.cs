namespace Task_2
{
    internal class BalaxyEbook : Balaxy , Ebook
    {
        public string Brand;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Brand " + Brand);
            Console.WriteLine("DeviceType" + DeviceType);
        }
        public BalaxyEbook(string brand, string devicetType)
        {
            Brand = brand;
            DeviceType = devicetType;
        }
    }
}
