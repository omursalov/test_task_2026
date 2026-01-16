namespace TR.Connectors.Api.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Role()
        {
            Id = Guid.NewGuid();
        }

        public Role(string id, string name, string description) : this()
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(id))
                throw new Exception(string.IsNullOrWhiteSpace(name) ? "name" : "id");
            //Id = id;
            Name = name;
            Description = description;
        }
    }
}