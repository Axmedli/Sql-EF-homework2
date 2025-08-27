public class User
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public bool Gender { get; set; }

    public User() { }
    public User(int userId, string userName, string password, string firstName, string lastName, int age, bool gender)
    {
        Id = userId;
        UserName = userName;
        Password = password;
        FirstName = firstName;
        LastName = lastName;
        Age = age;
        Gender = gender;
    }

}