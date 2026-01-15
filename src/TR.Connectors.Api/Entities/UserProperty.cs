namespace TR.Connectors.Api.Entities;

public sealed class UserProperty
{
    public Guid Id { get; private set; }

    public string Name { get; set; }
    public string Value { get; set; }

    public UserProperty(string name, string value)
    {
        Id = Guid.NewGuid();
        if (string.IsNullOrEmpty(name))
            throw new Exception("name");
        Name = name;
        Value = value;
    }
}