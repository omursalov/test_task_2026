namespace TR.Connectors.Api.Entities;

public sealed class UserProperty
{
    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Value { get; set; }

    public UserProperty()
    {
        Id = Guid.NewGuid();
    }

    public UserProperty(string name, string value) : this()
    {
        if (string.IsNullOrEmpty(name))
            throw new Exception("name");
        Name = name;
        Value = value;
    }
}