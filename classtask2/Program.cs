

List<User> users = new List<User>();

var user1 = new User("Alice", "Smith", "alice", "password123");
var user2 = new User("Bob", "Johnson", "bob", "secure456");
users.Add(user1);
users.Add(user2);


string username = Console.ReadLine();
string password = Console.ReadLine();

bool found = false;
foreach (var user in users)
{
    if (user.Username == username && user.Password == password)
    {
        found = true;
        break;
    }
}

if (found)
{
    Console.WriteLine($"Login successful!");
}
else
{
    Console.WriteLine("Login failed. Invalid username or password.");
}