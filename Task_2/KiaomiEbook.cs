namespace Task_2
{
    internal class KiaomiEbook : Kiaomi, Ebook
    {
        public string ModelName;
        public string DeviceType;
        public void ShowInfo()
        {
            Console.WriteLine("Model is " + ModelName);
            Console.WriteLine("Serial number " + DeviceType);
        }

        public KiaomiEbook(string modelName, string deviceType)
        {
            ModelName = modelName;
            DeviceType = deviceType;
        }
    }
}
