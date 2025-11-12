// See https://aka.ms/new-console-template for more information

Console.WriteLine("Write Your Name and Your XP");

string name = Console.ReadLine();
int XP = int.Parse(Console.ReadLine());

string level = "";

if (XP < 1000)
{
     level = "Iron";
}
else if (XP > 1001 && XP < 2000)
{
     level = "Bronze";
}
else if (XP > 2001 && XP < 5000)
{
     level = "Silver";
}
else if (XP > 5001 && XP < 7000)
{
     level = "Gold";
}
else if (XP > 7001 && XP < 8000)
{
     level = "Platinum";
}
else if (XP > 8001 && XP < 9000)
{
     level = "Ascending";
}
else if (XP > 9001 && XP < 10000)
{
     level = "Immortal";
}
else if (XP >= 10001)
{
     level = "Radiant";
}

Console.WriteLine($"The Hero **{name}** is at the level **{level}**");
