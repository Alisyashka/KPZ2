namespace Task_2
{
    internal class KiaomiLapTop : Kiaomi, LapTop
    {
        public string ModelName;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Model is " + ModelName);
            Console.WriteLine("Serial number " + DeviceType);
        }
        public KiaomiLapTop(string modelName, string deviceType) 
        {
            ModelName = modelName;
            DeviceType = deviceType;
        }
    }
}
