namespace Task_2
{
    internal interface MainDeviceFactoryInterface
    {
        string Brand { get; set; }
        string DeviceType { get; set; }
        LapTop CreateLaptop();
        Netbook CreateNetbook();
        Ebook CreateEBook();
    }
}
