namespace OOP_Arv
{
     class Program
    {
        static void Main(string[] args)
        {
            {
                // Initiera djur
                Animal genericAnimal = new Animal("Mystery Animal", 1, "Black", 10.0, "Cave");
                Elephant dumbo = new Elephant();
                Tiger shereKhan = new Tiger();
                Parrot polly = new Parrot();
                Chihuahua tiny = new Chihuahua();
                Bulldog brutus = new Bulldog();

                // Djur gör sina ljud
                Console.WriteLine("--- Djuren låter ---");
                genericAnimal.MakeSound();
                dumbo.MakeSound();
                shereKhan.MakeSound();
                polly.MakeSound();
                tiny.MakeSound();
                brutus.MakeSound();

                // Djur gör specialgrejer
                Console.WriteLine("\n--- Specialmetoder ---");
                dumbo.SprayWater();
                shereKhan.Hunt();
                polly.Fly();
                tiny.Shake();
                brutus.Snore();
            }
        }
    }
}
