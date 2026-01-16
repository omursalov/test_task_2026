using System.ComponentModel.DataAnnotations;

namespace TR.Connectors.Api.Entities;

public sealed class User
{
    [Key]
    public Guid Id { get; set; }
    public string Login { get; set; }
    public string HashPassword { get; set; }
    public IList<UserProperty> Properties { get; set; }
    public string Status { get; set; }

    public User(string login, string hashPassword)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(hashPassword))
            throw new Exception(string.IsNullOrWhiteSpace(login) ? "login" : "password");

        Login = login;
        HashPassword = hashPassword;

        Status = "Unlock";
        Properties = new List<UserProperty>();
    }
}