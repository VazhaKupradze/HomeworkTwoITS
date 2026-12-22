/*შექმენით პატარა კონსოლური პროგრამა სტუდენტების შეფასებების სამართავად.
პროგრამამ მომხმარებელს უნდა შესთავაზოს მენიუ:
1. სტუდენტის დამატება
2. სტუდენტების სიის ნახვა
3. შეფასებების ნახვა
4. საშუალო ქულის გამოთვლა
5. გამოსვლა
მოთხოვნები:
1. გამოიყენეთ do while, რათა მენიუ მუდმივად გამოჩნდეს, სანამ მომხმარებელი გამოსვლას არ აირჩევს.
2. გამოიყენეთ List, სადაც შეინახავთ სტუდენტების სახელებს.
3. გამოიყენეთ List, სადაც შეინახავთ სტუდენტების ქულებს.
4. სტუდენტის დამატებისას მომხმარებელს შეაყვანინეთ სახელი და ქულა (0-დან 100-მდე).
5. გამოიყენეთ foreach სტუდენტების სიის გამოსატანად.
6. გამოიყენეთ for საშუალო ქულის გამოსათვლელად.
7. გამოიყენეთ try-catch არასწორი მონაცემების დასამუშავებლად.
8. არ დაუშვათ ქულის შეყვანა 0-ზე ნაკლები ან 100-ზე მეტი.
9. თუ სტუდენტი ჯერ არ არის დამატებული, შესაბამისი შეტყობინება გამოიტანეთ.*/

List<string> students = new List<string>()
{
};
List<int> grades = new List<int>
{
};
while (true)
{
    try
    {
        Console.WriteLine("1.Add a student and Grade");
        Console.WriteLine("2.List of students");
        Console.WriteLine("3.View grades");
        Console.WriteLine("4.Students average score");
        Console.WriteLine("5.Exit");

        int oppNumber = int.Parse(Console.ReadLine());

        if (oppNumber == 1)
        {
            Console.WriteLine("Enter Student Name: ");
            string newStudent = Console.ReadLine();

            Console.WriteLine("Enter Student Grade: ");
            int newGrade = int.Parse(Console.ReadLine());
            if (newGrade < 0 || newGrade > 100)
            {
                Console.WriteLine("Out of Range, Try again!");
            }
            else
            {
                students.Add(newStudent);
                grades.Add(newGrade);
            }
        }
        else if (oppNumber == 2)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students added yet.");
            }
            else
            {
                foreach (string student in students)
                {
                    Console.WriteLine(student);
                }
            }
        }
        else if (oppNumber == 3)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students added yet.");
            }
            else
            {
                for (int i = 0; i < students.Count; i++)
                {
                    Console.WriteLine($"{students[i]} - {grades[i]}");
                }
            }
        }
        else if (oppNumber == 4)
        {
            if (grades.Count == 0)
            {
                Console.WriteLine("No students added yet.");
            }
            else
            {
                double sum = 0;
                for (int i = 0; i < grades.Count; i++)
                {
                    sum += grades[i];
                }
                double avarage = sum / grades.Count;
                Console.WriteLine($"Average Score: {avarage}");
            }
        }
        else if (oppNumber == 5)
        {
            Console.WriteLine("Goodbye");
            break;
        }
        else
        {
            throw new FormatException();
        }
    }
    catch (Exception)
    {
        Console.WriteLine($"Wrong Command try again!");
    }
}