/*შექმენით სტუდენტების მასივი:
string[] students =
{
"Nika",
"Giorgi",
"Ana",
"Mariam",
"Luka"
};
foreach ციკლის გამოყენებით დაბეჭდეთ ყველა სტუდენტის სახელი.
დამატებითი პირობა:
· დაითვალეთ სტუდენტების რაოდენობა.
· თითოეულ სტუდენტს მიანიჭეთ ნომერი.
· დაბეჭდეთ მხოლოდ ის სტუდენტები, რომელთა სახელიც 4 სიმბოლოზე მეტია.*/

string[] students =
{
"Nika",
"Giorgi",
"Ana",
"Mariam",
"Luka"
};

Console.WriteLine("\nAll Students:");
foreach (var student in students)
{
    Console.WriteLine(student);
}

Console.WriteLine("\nStudents Quantity:");
Console.WriteLine(students.Length);

Console.WriteLine("\nStudents with numbers:");
int studentNums = 0;

foreach (var student in students)
{
    studentNums++;
    Console.WriteLine($"{studentNums}.{student}");
}


Console.WriteLine("\nStudents more than four symbols:");

foreach (var student in students) 
{
    if (student.Length > 4)
    {
        Console.WriteLine(student);
    }
}
