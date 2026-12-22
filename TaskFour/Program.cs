/*შექმენით პროგრამა, რომელიც მომხმარებელს სთხოვს პაროლის შეყვანას.
სწორი პაროლია: admin123.
პროგრამამ მომხმარებელს პაროლი უნდა სთხოვოს მანამ, სანამ სწორ პაროლს არ შეიყვანს.
გამოიყენეთ while ციკლი.
დამატებითი პირობა: წარმატებული ავტორიზაციის შემდეგ გამოიტანეთ შეტყობინება:
Welcome to the system!*/

string password = "admin123";
Console.WriteLine("Username: admin");

while (true)
{
    Console.WriteLine("Password: ");

    string passToMatch = Console.ReadLine();

    if (passToMatch == password)
	{
        Console.WriteLine("Welcome to the system!");
        break;
	}
	else
	{
        Console.WriteLine("Try again!");
    }
}