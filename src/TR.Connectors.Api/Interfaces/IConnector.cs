using TR.Connectors.Api.Entities;

namespace TR.Connectors.Api.Interfaces;
public interface IConnector
{
    public ILogger Logger { get; set; }

    void StartUp(string connectionString);

    void CreateUser(User user);
    bool IsUserExists(string userLogin);

    IList<string> GetAllRoles();
    void AddUserRoles(string userLogin, params string[] roles);
    void RemoveUserRoles(string userLogin, params string[] roles);
    IList<string> GetUserRoles(string userLogin);

    IList<string> GetAllRights();
    void AddUserRights(string userLogin, params string[] rights);
    void RemoveUserRights(string userLogin, params string[] rights);
    IList<string> GetUserRights(string userLogin);

    IEnumerable<Property> GetAllProperties();
    IEnumerable<UserProperty> GetUserProperties(string userLogin);
    void UpdateUserProperties(IEnumerable<UserProperty> properties, string userLogin);
}