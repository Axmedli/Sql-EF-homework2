using Microsoft.Extensions.Configuration;

var builder = new ConfigurationBuilder();
builder.SetBasePath(Directory.GetCurrentDirectory())
       .AddJsonFile("appsettings.json");

var config = builder.Build();
string connectionString = config.GetConnectionString("MyJsonCS")!;
UserContext.ConnectionString = connectionString;


while (true)
{
    Console.WriteLine("1.Sign In");
    Console.WriteLine("2.Sign Up");
    Console.WriteLine("3.Exit");
    Console.Write("Option: ");
    string option = Console.ReadLine()!;

    switch (option)

    {
        case "1":
            Aplication.SignIn();
            break;
        case "2":
            Aplication.SignUp();
            break;
        case "3":
            Console.WriteLine("Exiting...");
            break;
        default:
            Console.Clear();
            Console.WriteLine("Invalid option Please try again.");
            break;
    }
}
