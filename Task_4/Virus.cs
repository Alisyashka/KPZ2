namespace Task_4
{
    internal class Virus : VirusInterface
    {
        public int Age;
        public int Weight;
        public string Name;
        public string Type;

        public List<Virus> viruses = new List<Virus>();

        public Virus(int age, int weight, string name, string type)
        {
            Age = age;
            Weight = weight;
            Name = name;
            Type = type;
        }

        public VirusInterface Clone()
        {
            Virus clone = new Virus(Age,Weight, Name, Type);

            foreach (Virus virus in viruses)
            {
                clone.viruses.Add((Virus)virus.Clone());
            }
            return clone;
        }
        public void AddChild(Virus child)
        {
            viruses.Add(child);
        }

        public void ShowInfo()
        {
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Type: " + Type);
            Console.WriteLine("All childs :");
            foreach(var virus in viruses)
            {
                Console.Write(virus.Name + " ");

            }
            Console.Write("\n \n");
        }

    }
}
