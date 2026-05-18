using System.Runtime.CompilerServices;

namespace Task_2
{
    internal class IProneEbook : IProne, Ebook
    {
        public string Brand;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Brand " + Brand);
            Console.WriteLine("DeviceType" + DeviceType);
        }
        public IProneEbook(string brand, string deviceType)
        {
            Brand = brand;
            DeviceType = deviceType;
        }
    }
}
