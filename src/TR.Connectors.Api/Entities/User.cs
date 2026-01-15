namespace TR.Connectors.Api.Entities;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Login { get; set; }
    public string HashPassword { get; set; }
    public IEnumerable<UserProperty> Properties { get; set; }

    public User()
    {
        Id = Guid.NewGuid();
    }

    public User(string login, string hashPassword) : this()
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(hashPassword))
            throw new Exception(string.IsNullOrWhiteSpace(login) ? "login" : "password");
        HashPassword = hashPassword;
        Login = login;
        Properties = Array.Empty<UserProperty>();
    }
}