// Console.WriteLine("What's your name?");
// string Name = Console.ReadLine();
// if (Name != "Linus")
//     Console.WriteLine($"Hello {Name}, how are you?");
// else
//     Console.WriteLine("Hello Dev");
// Console.ReadLine();


Console.WriteLine("What is your name?");
string Name = Console.ReadLine();
Console.WriteLine("Should I call you smart or stupid?");
string IQ = Console.ReadLine();
Console.WriteLine("Name one type of parent.");
string parent = Console.ReadLine();
Console.WriteLine("Name a nationality.");
string nationality = Console.ReadLine();
if (IQ == "Smart" | IQ == "smart")
    Console.WriteLine($"Hello, {Name}. You and your {nationality} {parent} are quite the geniuses. ");
else if (IQ == "Stupid" | IQ == "stupid")
    Console.WriteLine($"Hello, {Name}. You and your {nationality} {parent} are quite the idiots. ");
else
    Console.WriteLine($"{Name} didn't follow instructions");
Console.ReadLine();
    