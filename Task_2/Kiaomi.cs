namespace Task_2
{
    internal class Kiaomi : MainDeviceFactoryInterface
    {
        public string Brand { get; set;  }
        public string DeviceType { get; set; }
        public LapTop CreateLaptop()
        {
            return new KiaomiLapTop("Kiaomi", "LapTop");
        }
        public Netbook CreateNetbook()
        {
            return new KiaomiNetbook("Kiaomi", "Netbook");
        }
        public Ebook CreateEBook()
        {
            return new KiaomiEbook("Kiaomi", "Ebook");
        }
    }
}
