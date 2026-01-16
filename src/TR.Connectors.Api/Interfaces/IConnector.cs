using TR.Connectors.Api.Entities;

namespace TR.Connectors.Api.Interfaces;
public interface IConnector
{
    public ILogger Logger { get; set; }

    void StartUp(string connectionString);

    void CreateUser(User user);
    bool IsUserExists(string userLogin);

    IEnumerable<Property> GetAllProperties();
    IEnumerable<UserProperty> GetUserProperties(string userLogin);
    void UpdateUserProperties(IEnumerable<UserProperty> properties, string userLogin);

    IDictionary<Guid, string> GetAllPermissions();
    void AddUserPermissions(string userLogin, IEnumerable<string> rightIds);
    void RemoveUserPermissions(string userLogin, IEnumerable<string> rightIds);
    IDictionary<Guid, string> GetUserPermissions(string userLogin);
}