/*შექმენით მარტივი კალკულატორი.
მომხმარებელმა უნდა შეიყვანოს:
· პირველი რიცხვი.
· მეორე რიცხვი.
· მათემატიკური ოპერაცია(+, -, *, /).
პროგრამამ უნდა შეასრულოს შესაბამისი მოქმედება.
აუცილებელი პირობები:
· გამოიყენეთ try-catch.
· დაამუშავეთ FormatException.
· დაამუშავეთ DivideByZeroException.
· არ დაუშვათ არასწორი ოპერაციის შესრულება.*/

while (true)
{
    try
    {
        Console.WriteLine("Enter First Number");
        double firstNum = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter Second Number");
        double secondNum = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter Operation");
        char operation = char.Parse(Console.ReadLine());

        if (operation == '+')
        {
            Console.WriteLine($"{firstNum} + {secondNum} = {firstNum + secondNum}");
        }
        else if (operation == '-')
        {
            Console.WriteLine($"{firstNum} - {secondNum} = {firstNum - secondNum}");
        }
        else if (operation == '*')
        {
            Console.WriteLine($"{firstNum} * {secondNum} = {firstNum * secondNum}");
        }
        else if (operation == '/' && secondNum == 0)
        {
            throw new DivideByZeroException();
        }
        else if (operation == '/')
        {
            Console.WriteLine($"{firstNum} / {secondNum} = {firstNum / secondNum}");
        }
        else
        {
            throw new FormatException();
        }
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Division by 0 is not allowed.");
    }
    catch (FormatException)
    {
        Console.WriteLine($"Invalid input");
    }

    Console.WriteLine("If you want to cancel press N?");
    var contApp = Console.ReadKey();

    if (contApp.KeyChar == 'n' || contApp.KeyChar == 'N')
    {
        break;
    }
}