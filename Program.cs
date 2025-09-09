
// Using a for loop to print stars
bool running = true;
bool validSize = false;
bool validCount = false;
bool validExit = false;
string count = "";
string size = "";
int n;

/*
    Star:   *
           ***
          *****
           ***
            *
*/




Console.WriteLine("Welcome to Star Factory!");
Console.WriteLine("Choose the size and number of stars you would like to print, or enter 'q' to exit the program at any time!");

while (running == true)
{
    while (validSize == false)
    {
        Console.Write("Choose the size of your Star: ");
        size = Console.ReadLine() ?? "Null";

        if (size == "q")
        {
            Console.WriteLine("Quiting...");
            Environment.Exit(0);
        }

        else if (int.TryParse(size, out int result) == true && result > 0)
        {
            validSize = true;
        }

        else
        {
            Console.WriteLine("You did not enter a valid size.");
        }
    }

    while (validCount == false)
    {
        Console.Write("Choose the number of stars you would like to print: ");
        count = Console.ReadLine() ?? "Null";

        if (count == "q")
        {
            Console.WriteLine("Quiting...");
            Environment.Exit(0);
        }

        else if (int.TryParse(count, out int result) == true && result > 0)
        {
            validCount = true;
        }

        else
        {
            Console.WriteLine("You did not enter a valid count.");
        }
    }

    Console.WriteLine("Printing your stars...");

    int countInt = int.Parse(count);
    n = int.Parse(size);

    for (int i = 0; i < countInt; i++)
    {
        StarMaker.PrintStar(n);
    }
    Console.WriteLine("Done!");

    while (validExit == false)
    {
        Console.Write("Would you like to print more stars? (y/n): ");
        string again = Console.ReadLine() ?? "n";
        if (again.ToLower() == "y")
        {
            validSize = false;
            validCount = false;
            break;
        }
        else if (again.ToLower() == "n" || again.ToLower() == "q")
        {
            validExit = true;
            running = false;
            Console.WriteLine("Quiting...");
        }
        else
        {
            validExit = false;
            Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
        }
    }
}