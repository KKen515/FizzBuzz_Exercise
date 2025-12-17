var numberLoop = true;
while (numberLoop)
{

Console.WriteLine("Enter a number");

    var userInput = Console.ReadLine();
    int number = int.Parse(userInput);

    if (number % 5 == 0 && number % 3 == 0)
    {
        Thread.Sleep(2000);
        Console.WriteLine("FizzBuzz");
        Thread.Sleep(500);
        Console.Write(".");
        Thread.Sleep(500);
        Console.Write(".");
        Thread.Sleep(500);
        Console.WriteLine(".");
    }
    else if (number % 3 == 0)
    {
        Thread.Sleep(2000);
        Console.WriteLine("Fizz");
        Thread.Sleep(500);
        Console.Write(".");
        Thread.Sleep(500);
        Console.Write(".");
        Thread.Sleep(500);
        Console.WriteLine(".");
    }
    else if (number % 5 == 0)
    {
        Thread.Sleep(2000);
        Console.WriteLine("Buzz");
        Thread.Sleep(500);
        Console.Write(".");
        Thread.Sleep(500);
        Console.Write(".");
        Thread.Sleep(500);
        Console.WriteLine(".");
    }
    else
    {
        Thread.Sleep(2000);
        Console.WriteLine("No FizzBuzz");
        numberLoop = false;
    }

}

