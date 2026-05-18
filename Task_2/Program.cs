namespace Task_2
{
    public class MainProgram
    {
        public static void Main(string[] args)
        {
            var DeviseFactory = new IProne();
            var DeviseIproneLapTop = DeviseFactory.CreateLaptop();
            var DeviseIproneNetbook = DeviseFactory.CreateNetbook();

            DeviseIproneLapTop.ShowInfo();
            DeviseIproneNetbook.ShowInfo();
        } 

    }
}