/*მოცემულია მასივი:
int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };
დაწერეთ პროგრამა foreach ციკლის გამოყენებით, რომელიც:
· გამოთვლის ყველა რიცხვის ჯამს.
· იპოვის ყველაზე დიდ რიცხვს.
· იპოვის ყველაზე პატარა რიცხვს.
· დაითვლის ლუწი რიცხვების რაოდენობას.*/

int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };

int sum = 0;
int max = numbers[0];
int min = numbers[0];
int evenNumbers = default;

foreach (var number in numbers)
{
    sum += number;
    if (number > max)
    {
        max = number; 
    }
    if (number < min)
    {
        min = number;
    }
    if (number % 2 == 0)
    {
        evenNumbers++;
    }
}
Console.WriteLine($"All number sum: {sum}");
Console.WriteLine("");
Console.WriteLine($"Max number: {max}");
Console.WriteLine("");
Console.WriteLine($"Min number: {min}");
Console.WriteLine("");
Console.WriteLine($"Even numbers quantity: {evenNumbers}");
