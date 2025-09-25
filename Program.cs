// to check if a year is a leap year or not

Console.WriteLine("Type a year here");
int x = Convert.ToInt32(Console.ReadLine()); //to make sure it can be divided as a number not a string

if (x % 4 == 0 && x % 100 == 0 && x % 400 == 0)
{
    Console.WriteLine($"{x} is a leap year!");
}
else
{
    Console.WriteLine($"{x} is not a leap year!");
}
Console.WriteLine("");

