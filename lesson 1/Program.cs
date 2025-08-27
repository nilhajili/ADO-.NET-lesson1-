namespace lesson_1;
using System.Data.SqlClient;

class Program
{
    static void Main(string[] args)
    {
        string connString = "Server=localhost,1433;Database=UsersDB;User Id=sa;Password=StrongPassw0rd;TrustServerCertificate=True;";


        UsersDatabase db = new UsersDatabase(connString);

        while (true)
        {
            Console.WriteLine("\nMENU");
            Console.WriteLine("1. Sign Up");
            Console.WriteLine("2. Sign In");
            Console.WriteLine("3. Exit");
            Console.Write("Seçiminiz: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SignUp(db);
                    break;
                case "2":
                    SignIn(db);
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Yanlis secdin");
                    break;
            }
        }
    }

    static void SignUp(UsersDatabase db)
    {
        Console.Write("UserName: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        Console.Write("First Name: ");
        string fname = Console.ReadLine();

        Console.Write("Last Name: ");
        string lname = Console.ReadLine();

        Console.Write("Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Gender M/F: ");
        bool gender = Console.ReadLine().ToUpper() == "M";

        User user = new User
        {
            UserName = username,
            Password = password,
            FirstName = fname,
            LastName = lname,
            Age = age,
            Gender = gender
        };

        if (db.AddUser(user))
            Console.WriteLine("Qeydiyyatdan kecdiniz");
        else
            Console.WriteLine("Bele adam uje var");
    }

    static void SignIn(UsersDatabase db)
    {
        Console.Write("UserName: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        var user = db.GetUser(username, password);

        if (user != null)
            Console.WriteLine($" {user.FirstName} {user.LastName}");
        else
            Console.WriteLine("Bele adam yoxdu databasede");
    }
}
