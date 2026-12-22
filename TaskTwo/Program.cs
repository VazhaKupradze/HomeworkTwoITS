/*მომხმარებელს შეაყვანინეთ რიცხვი N.
პროგრამამ უნდა გამოთვალოს 1-დან N-მდე არსებული ყველა რიცხვის ჯამი.
მაგალითი:
Input: 5
Output: 15
ახსნა: 1 + 2 + 3 + 4 + 5 = 15
გამოიყენეთ for ციკლი.*/

Console.WriteLine("Input: ");
int number = int.Parse(Console.ReadLine());

int sum = 0;

Console.Write("Output: ");
for (int i = 1; i <= number; i++)
{
    Console.Write(i);
    if (i != number)
    {
        Console.Write(" + ");
    }
    sum += i;
}
Console.WriteLine($" = {sum}");