int part;


Console.WriteLine("would you like to see part1,2 or 3?");
part = Convert.ToInt32(Console.ReadLine());
if (part == 1)
{
    string magicword;

    Console.WriteLine("Whats the magic word?");
    magicword = Console.ReadLine();
    string lowercase = magicword.ToLower();
    if (lowercase == "please")
    {
        Console.WriteLine("You're welcome");
    }
}
if (part == 2)
{
    int age;
    string name;
    Console.WriteLine("whats your name?");
    name = Console.ReadLine();
    Console.WriteLine(" HOW OLD ARE YOU?");
    age = Convert.ToInt32(Console.ReadLine());
    if (age < 16)
    {
        Console.WriteLine("YOU CAN'T DRIVE " + name);
    }
    if (age < 18)
    {
        Console.WriteLine("YOU CAN' VOTE " + name);
    }
    if (age < 25)
    {
        Console.WriteLine(" YOU CAN'T RENT A CAR " + name);
    }
    if (age > 25)
    {
        Console.WriteLine("YOU CAN DO ANYTHING LEGAL " + name);
    }
}
if (part == 3)
{
    double temperature;

    Console.WriteLine(" WHAT TEMPURATURE IS FREEZING!!!");
    temperature = Convert.ToDouble(Console.ReadLine());
    if (temperature == 0)
    {
        Console.WriteLine(" ah yes, " + temperature + " celsius is correct");
    }
    if (temperature == 32)
    {
        Console.WriteLine("ah yes, " + temperature + " fahrenheit is correct");
    }
    if (temperature == 273.2)
    {
        Console.WriteLine("ahh yes," + temperature + " Kelvin is correct");
    }
}