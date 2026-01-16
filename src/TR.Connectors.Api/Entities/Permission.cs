namespace TR.Connectors.Api.Entities;

public sealed class Permission
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public Permission() 
    {
        Id = Guid.NewGuid();
    }

    public Permission(string id, string name, string description) : this()
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(id))
            throw new Exception(string.IsNullOrWhiteSpace(name) ? "name" : "id");
        // Id = id;
        Name = name;
        Description = description;
    }
}