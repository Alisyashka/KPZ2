namespace Task_2
{
    internal class IProne : MainDeviceFactoryInterface
    {

        public string Brand { get; set; }
        public string DeviceType { get; set; }
        public LapTop CreateLaptop()
        {
            return new IProneLapTop("Iprone", "LapTop");
        }
        public Netbook CreateNetbook()
        {
            return new IProneNetbook("Iprone", "Netbook");
        }
        public Ebook CreateEBook()
        {
            return new IProneEbook("Iprone", "Ebook");
        }
    }
}
