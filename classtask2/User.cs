

public class User
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Username { get; set; }
    private string _password;

    public string Password { get { return _password; } }

    public User()
    {

    }

    public User(string firstName, string lastName, string username, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Username = username;
        if (password.Length >= 6)
        {
            _password = password;
        }
        else
        {
            Console.WriteLine("Error: Password must be at least 6 characters long.");
        }
    }

    public void SetPassword(string newPassword)
    {
        if (newPassword.Length < 6)
        {
            Console.WriteLine("Error: Password must be at least 6 characters long.");
            return;
        }

        _password = newPassword;
    }
}