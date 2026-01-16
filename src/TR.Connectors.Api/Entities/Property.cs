namespace TR.Connectors.Api.Entities;

public sealed class Property
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public Property()
    {
        Id = Guid.NewGuid();
    }

    public Property(string name, string description) : this()
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("name");
        Name = name;
        Description = description;
    }
}