using System.ComponentModel.DataAnnotations;

namespace TR.Connectors.Api.Entities;

public sealed class UserProperty
{
    [Key]
    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Value { get; set; }

    public UserProperty(string name, string value)
    {
        if (string.IsNullOrEmpty(name))
            throw new Exception("name");

        Name = name;
        Value = value;
    }
}