namespace Task_2
{
    internal class Balaxy : MainDeviceFactoryInterface
    {
        public string Brand { get; set; }
        public string DeviceType { get; set; }
        public LapTop CreateLaptop()
        {
            return new BalaxyLapTop("Balaxy", "LapTop");
        }
        public Netbook CreateNetbook()
        {
            return new BalaxyNetbook("Balaxy", "Netbook");
        }
        public Ebook CreateEBook()
        {
            return new BalaxyEbook("Balaxy", "Ebook");
        }
    }
}
