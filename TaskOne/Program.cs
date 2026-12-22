/*დაწერეთ პროგრამა, რომელიც for ციკლის გამოყენებით დაბეჭდავს რიცხვებს 1-დან 100-მდე.
დამატებითი პირობა:
· დაბეჭდეთ მხოლოდ ლუწი რიცხვები.
· დაბეჭდეთ მხოლოდ კენტი რიცხვები.
· დაბეჭდეთ რიცხვები 100-დან 1-მდე.*/
Console.WriteLine("1 to 100");
Console.WriteLine("");
for (int i = 1; i <= 100; i++)
{
    Console.WriteLine(i);
}
Console.WriteLine("");
Console.WriteLine("Even Numbers");
Console.WriteLine("");
for (int i = 1; i <= 100; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}
Console.WriteLine("");
Console.WriteLine("Odd Numbers");
Console.WriteLine("");
for (int i = 1; i <= 100; i++)
{
    if (i % 2 == 1)
    {
        Console.WriteLine(i);
    }
}
Console.WriteLine("");
Console.WriteLine("100 to 1");
Console.WriteLine("");
for (int i = 100; i >= 1; i--)
{
    Console.WriteLine(i);
}