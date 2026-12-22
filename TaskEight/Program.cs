/*გამოიყენეთ Nested Loops და დაბეჭდეთ შემდეგი ფიგურა:
*
**
***
****
*****
******
დამატებითი პირობა: მომხმარებელმა თავად უნდა განსაზღვროს, რამდენი სტრიქონი უნდა ჰქონდეს სამკუთხედს.*/

Console.WriteLine("Enter how many lines you want: ");
int linesQuant = int.Parse(Console.ReadLine());

for (int i = 1; i <= linesQuant; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine("");
}
