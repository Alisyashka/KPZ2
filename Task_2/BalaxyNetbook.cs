namespace Task_2
{
    internal class BalaxyNetbook : Balaxy , Netbook
    {
        public string Brand;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Brand " + Brand);
            Console.WriteLine("DeviceType" + DeviceType);
        }
        public BalaxyNetbook(string brand, string DiviceType)
        {
            Brand = brand;
            DeviceType = DiviceType;
        } 
    }
}
