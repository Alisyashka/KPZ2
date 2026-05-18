namespace Task_5
{
    internal class Character
    {
        public int Height { get; set; }
        public string BodyType { get; set; }
        public string HairColor { get; set; }
        public string EyeColor { get; set; }
        public string Weapon { get; set; }

        public void ShowInfo()
        {
            Console.WriteLine("Character info:");
            Console.WriteLine("Height: " + Height);
            Console.WriteLine("Body type: " + BodyType);
            Console.WriteLine("Hair color: "  + HairColor);
            Console.WriteLine($"Eye color: " + EyeColor);
            Console.WriteLine($"Weapon: " + Weapon);
        }
    }
}