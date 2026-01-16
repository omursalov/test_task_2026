namespace TR.Connectors.Api.Entities;

public sealed class User
{
    public Guid Id { get; set; }
    public string Login { get; set; }
    public string HashPassword { get; set; }
    public IEnumerable<UserProperty> Properties { get; set; }
    public string Status { get; set; }

    public User()
    {
        Id = Guid.NewGuid();
        Status = "Unlock";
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