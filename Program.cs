Console.WriteLine("Welcome to my Tamagotchi game for coding class. :D");

Console.WriteLine("Name your pet");
string petName =Console.ReadLine();
Console.WriteLine(petName + " is here!");

int fullness = 50;
int happiness = 50;
int energy = 50;

Console.WriteLine("Fullness: " + fullness);
Console.WriteLine("Happiness: " + happiness);
Console.WriteLine("Energy: " + energy);

Console.WriteLine("Would you like to play with your pet?");
string answer = Console.ReadLine();
if (answer == "yes")
{
    happiness = happiness + 20;
}

Console.WriteLine("Fullness: " + fullness);
Console.WriteLine("Happiness: " + happiness);
Console.WriteLine("Energy: " + energy);