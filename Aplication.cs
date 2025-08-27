public class Aplication
{
    public static void SignIn()
    {
        Console.Write("Enter Username: ");
        string username = Console.ReadLine()!;
        Console.Write("Enter Password: ");
        string password = Console.ReadLine()!;

        using (UserContext context = new())
        {
            var user = context.Users
                .FirstOrDefault(u => u.UserName == username && u.Password == password);

            if (user != null)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Welcome {user.FirstName} {user.LastName}!");
                Console.ResetColor();
            }
            else
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid username or password!");
                Console.ResetColor();
            }
        }
    }

    public static void SignUp()
    {
        Console.Write("Enter Username: ");
        string username = Console.ReadLine()!;
        Console.Write("Enter Password: ");
        string password = Console.ReadLine()!;
        Console.Write("First Name: ");
        string firstName = Console.ReadLine()!;
        Console.Write("Last Name: ");
        string lastName = Console.ReadLine()!;
        Console.Write("Age: ");
        int age = int.Parse(Console.ReadLine()!);
        Console.Write("Gender (1=Male, 0=Female): ");
        bool gender = Console.ReadLine()! == "1";

        using (UserContext context = new())
        {
            if (context.Users.Any(u => u.UserName == username))
            {
                Console.Clear();
                Console.WriteLine("This username is already taken!");
                return;
            }

            User user = new()
            {
                UserName = username,
                Password = password, 
                FirstName = firstName,
                LastName = lastName,
                Age = age,
                Gender = gender
            };

            context.Users.Add(user);
            context.SaveChanges();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("User created successfully!");
            Console.ResetColor();
        }
    }
}
