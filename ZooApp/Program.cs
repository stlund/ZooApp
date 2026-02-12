namespace ZooApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string animalChoice = "";

            List<Animal> zooAnimals = new List<Animal>
            {
                new Lion("Leo"),
                new Elephant("Ella"),
                new Parrot("Polly")
            };
            // Prompt the user to choose an animal to create
            Console.WriteLine("Choice the animal to create");
            Console.WriteLine("1. Lion\n2. Elephant\n3. Parrot");
            animalChoice = Console.ReadLine();  // Store the user's choice in a variable

            switch (animalChoice)
            {
                case "1":
                    Console.Write("You chooced to create a Lion, what should we call it: ");
                    zooAnimals.Add(new Lion($"{Console.ReadLine()}"));
                    break;
                case "2":
                    Console.Write("You chooced to create an Elephant, what should we call it: ");
                    zooAnimals.Add(new Elephant($"{Console.ReadLine()}"));
                    break;
                case "3":
                    Console.Write("You chooced to create a Parrot, what should we call it: ");
                    zooAnimals.Add(new Parrot($"{Console.ReadLine()}"));
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please choose 1, 2, or 3.");
                    break;
            }

            // print all the animals in the zooAnnimals list
            foreach (var animal in zooAnimals)
            {
                Console.WriteLine($"This is {animal.Name}");
                animal.MakeSound();
                animal.Eat();
                Console.WriteLine(); // Add an empty line for better readability

            }
        }
    }
}
