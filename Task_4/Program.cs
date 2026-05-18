namespace Task_4
{
    internal class MainProgram
    {
        internal static void Main()
        {
            Virus parent = new Virus(0, 0, "Proto", "DNA");

            Virus child1 = (Virus)parent.Clone();
            child1.Age = 2;
            child1.Weight = 1;
            child1.Name = "Beta";
            child1.Type = "DNA";

            Virus child2 = (Virus)parent.Clone();
            child2.Age = 2;
            child2.Weight = 1;
            child2.Name = "Gamma";
            child2.Type = "DNA";

            Virus grandChild = (Virus)child1.Clone();
            grandChild.Age = 1;
            grandChild.Weight = 1;
            grandChild.Name = "Delta";
            grandChild.Type = "DNA";

            child1.AddChild(grandChild);
            parent.AddChild(child1);
            parent.AddChild(child2);

            parent.ShowInfo();
            child1.ShowInfo();
            child2.ShowInfo();
            grandChild.ShowInfo();
        }
    }
}