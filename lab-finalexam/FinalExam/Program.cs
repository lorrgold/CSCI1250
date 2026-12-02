//Question1();
//Question2();
//Question3();
//Question4();
//Question5();
//Question6();
//Question7();
//Question8();
//Question9();
//Question10();
//Question11();
//Question12();
//Question13();
//Question14();

static void Question1()
{
    System.Console.WriteLine("Welcome to CSCI 1250!");
    System.Console.WriteLine("My motto is \"Practice makes progress.\"");
    System.Console.WriteLine("Time to write some code.");
}

//fix stock
static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;

    System.Console.WriteLine($"Item: {itemName}");
    System.Console.WriteLine($"Quantity: {quantity}");
    System.Console.WriteLine($"Price: {price}");
    System.Console.WriteLine($"In stock: {inStock.ToString().ToUpper()}");

}

static void Question3()
{
    System.Console.Write("What is your name? ");
   string name = Console.ReadLine();
   System.Console.Write("How old are you? ");
   int age = int.Parse(Console.ReadLine()); 
   System.Console.WriteLine($"Hello, {name}! Next year you will be {age+1}.");
}

static void Question4()
{
    System.Console.Write("First whole number: ");
    int firstNumber = int.Parse(Console.ReadLine());
    System.Console.Write("Second whole number: ");
    int secondNumber = int.Parse(Console.ReadLine());
    System.Console.WriteLine($"{firstNumber} + {secondNumber} = {firstNumber+secondNumber}");
    System.Console.WriteLine($"{firstNumber} - {secondNumber} = {firstNumber-secondNumber}");
    System.Console.WriteLine($"{firstNumber} * {secondNumber} = {firstNumber*secondNumber}");
    System.Console.WriteLine($"{firstNumber} / {secondNumber} = {firstNumber/secondNumber}");
    System.Console.WriteLine($"{firstNumber} % {secondNumber} = {firstNumber%secondNumber}");
}

static void Question5()
{
    System.Console.Write("Radius of the circle: ");
    double radius = double.Parse(Console.ReadLine());
    double area = Math.Pow(radius, 2);
    area = Math.PI*area;
    System.Console.WriteLine($"Area: {Math.Round(area, 2)}");
}

static void Question6()
{
    System.Console.Write("Enter your score: ");
    int score = int.Parse(Console.ReadLine());
    if (score >= 90)
    {
        System.Console.WriteLine("Your grade is A.");
    }
    else if (score >= 80)
    {
        System.Console.WriteLine("Your grade is B.");
    }
    else if (score >= 70)
    {
        System.Console.WriteLine("Your grade is C.");
    }
    else if (score >= 60)
    {
        System.Console.WriteLine("Your grade is D.");
    }
    else
    {
        System.Console.WriteLine("Your grade is F.");
    }
}

static void Question7()
{
    System.Console.Write("Enter your age: ");
    int age = int.Parse(Console.ReadLine());
    if (age > 13 && age < 19)
    {
        System.Console.WriteLine("You are a teenager.");
    }
    else
    {
        System.Console.WriteLine("You are not a teenager.");
    }

    if (age < 12 || age >= 65)
    {
        System.Console.WriteLine("You get the discount ticket price.");
    }
    else
    {
        System.Console.WriteLine("You pay the regular ticket price.");
    }
}

static void Question8()
{
    int attempts = 0;
    string magicWord;
    System.Console.Write("Enter the magic word: ");
    magicWord = Console.ReadLine();
    attempts ++;
    while (magicWord != "please")
    {

        System.Console.Write("Try again: ");
        magicWord = Console.ReadLine();
        attempts ++;
    }
    System.Console.WriteLine($"Correct! It took you {attempts} attempts.");
}

static void Question9()
{
    System.Console.Write("Enter a positive whole number: ");
    int number = int.Parse(Console.ReadLine());
    int sum = 0;
    for (int i = number; i > 0; i--)
    {
        sum = sum + i;
    }
    System.Console.WriteLine($"The sum of the numbers from 1 to {number} is {sum}.");
}

static void Question10()
{
    System.Console.Write("Enter a number: ");
    double number = double.Parse(Console.ReadLine());
    System.Console.WriteLine($"{number} doubled is {number*2}");
    System.Console.Write("Go again? (y/n):  ");
    char choice = char.Parse(Console.ReadLine());
    do
    {
    System.Console.Write("Enter a number: ");
    number = double.Parse(Console.ReadLine());
    System.Console.WriteLine($"{number} doubled is {number*2}");
    System.Console.Write("Go again? (y/n): ");
    choice = char.Parse(Console.ReadLine());
    } while (choice == 'y');

    System.Console.WriteLine("Goodbye!");
}

static void Question11()
{
    System.Console.Write("How many rows? ");
    int rows = int.Parse(Console.ReadLine());
    for (int i = 0; i < rows; i++ )
    {
        for (int s = 0; s <= i; s++)
        {
            System.Console.Write("*");
        }
        System.Console.WriteLine(" ");
    }

}

static void Question12()
{
    System.Console.Write("Temperature in Celsius: ");
    double cTemp = double.Parse(Console.ReadLine());
    double fTemp = CelsiusToFahrenheit(cTemp);
    System.Console.WriteLine($"{cTemp} Celsius is {fTemp.ToString("F1")} Fahrenheit.");
}

static double CelsiusToFahrenheit (double temp)
{
    temp = temp*9;
    temp = temp/5;
    temp = temp+32;
    return temp;
}

static void Question13()
{
    int[] numbers = new int[5];
    for (int i = 0; i < numbers.Length; i++)
    {
        System.Console.Write($"Enter number {i+1}: ");
        numbers[i] = int.Parse(Console.ReadLine());
    }
    System.Console.WriteLine("In reverse order: ");
    for (int i = numbers.Length - 1; i >= 0; i-- )
    {
        System.Console.WriteLine(numbers[i]);
    }
}

static void Question14()
{
    System.Console.Write("Enter a word: ");
    string word = System.Console.ReadLine();
    System.Console.WriteLine($"Length: {word.Length}");
    System.Console.WriteLine($"Uppercase: {word.ToUpper()}");
    System.Console.WriteLine($"First letter: {word[0]}");
    System.Console.WriteLine($"Last letter: {word[word.Length-1]}");
}

//NOT FINISHED
static void Question15()
{
    string favFood1;
    string favFood2;
    string favfood3;
    System.Console.Write("Favorite food 1: ");
    favFood1 = Console.ReadLine();
    System.Console.Write("Favorite food 2: ");
    favFood2 = Console.ReadLine();
    System.Console.Write("Favorite food 3: ");
    favfood3 = Console.ReadLine();

}