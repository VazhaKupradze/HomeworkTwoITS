/*შექმენით პროგრამა, რომელშიც წინასწარ განსაზღვრული იქნება საიდუმლო რიცხვი, მაგალითად 25.
მომხმარებელმა უნდა გამოიცნოს ეს რიცხვი.
პროგრამამ უნდა შეამოწმოს:
· თუ შეყვანილი რიცხვი მეტია საიდუმლო რიცხვზე — დაბეჭდოს Too high!.
· თუ ნაკლებია — დაბეჭდოს Too low!.
· თუ სწორია — დაბეჭდოს Correct!.
გამოიყენეთ do while ციკლი.*/

Console.WriteLine("Enter Some Number: ");
int someNum = int.Parse(Console.ReadLine());

int secretNum = 0;
int attNum = 0;
do
{
    Console.WriteLine("Enter Secret Number: ");
    secretNum = int.Parse(Console.ReadLine());
    attNum++;

    if (someNum > secretNum)
    {
        Console.WriteLine("Too low!");
    }
    else if (someNum < secretNum)
    {
        Console.WriteLine("Too High!");
    }
    else if (someNum == secretNum)
    {
        Console.WriteLine("Correct!");
        Console.WriteLine($"Number of attempts: {attNum}");
        break;
    }
} while (someNum != secretNum);