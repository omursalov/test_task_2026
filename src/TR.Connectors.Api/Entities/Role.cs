namespace TR.Connectors.Api.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        /// <summary>
        /// Related to User
        /// </summary>
        public string Login { get; set; }

        public Role()
        {
            Id = Guid.NewGuid();
        }

        public Role(string name, string login, string? description = null) : this()
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(login))
                throw new Exception(string.IsNullOrWhiteSpace(name) ? "name" : "login");
            Name = name;
            Login = login;
            Description = description;
        }
    }
}