using System.ComponentModel.DataAnnotations;

namespace TR.Connectors.Api.Entities;

public sealed class Property
{
    [Key]
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public Property(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("name");

        Name = name;
        Description = description;
    }
}