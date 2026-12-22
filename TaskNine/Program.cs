/*Nested Loops-ის გამოყენებით შექმენით გამრავლების ტაბულა 1-დან 10-მდე.
შედეგი უნდა იყოს ცხრილის ფორმატში.
დამატებითი პირობა: მომხმარებელს უნდა შეეძლოს განსაზღვროს ტაბულის მაქსიმალური რიცხვი.*/

Console.WriteLine("Max number for Multiplication Table: ");
int maxNum = int.Parse(Console.ReadLine());

for (int firstNum = 1; firstNum <= maxNum; firstNum++)
{
    for (int secondNum = 1; secondNum <= maxNum; secondNum++)
    {
        Console.WriteLine($"{firstNum} * {secondNum} = {firstNum * secondNum}");
    }
    Console.WriteLine("");
}
