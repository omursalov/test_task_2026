namespace TR.Connectors.Api.Entities;

public sealed class Right
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    /// <summary>
    /// Related to user
    /// </summary>
    public string Login { get; set; }

    public Right() 
    {
        Id = Guid.NewGuid();
    }

    public Right(string name, string login, string? description = null) : this()
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(login))
            throw new Exception(string.IsNullOrWhiteSpace(name) ? "name" : "login");
        Name = name;
        Login = login;
        Description = description;
    }
}