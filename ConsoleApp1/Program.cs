Console.WriteLine("Enter a number: ");
int number = Console.Read();
if (number >= 1 && number <= 100)
{
    if (number % 3 == 0 && number % 5 == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    else if (number % 3 == 0 && !(number % 5 == 0))
    {
        Console.WriteLine("Fizz");
    }
    else if (number % 5 == 0 && !(number % 3 == 0))
    {
        Console.WriteLine("Buzz");
    }
    else
    {
        Console.Write(number);
    }
}
else
{
    Console.WriteLine("Error");
}

