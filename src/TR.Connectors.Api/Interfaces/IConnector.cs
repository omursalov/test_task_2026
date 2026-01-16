using TR.Connectors.Api.Entities;

namespace TR.Connectors.Api.Interfaces;
public interface IConnector
{
    public ILogger Logger { get; set; }

    void StartUp(string connectionString);

    #region Users
    void CreateUser(User user);
    bool IsUserExists(string userLogin);
    #endregion

    #region Roles
    IList<string> GetAllRoles();
    void AddUserRoles(string userLogin, params string[] roles);
    void RemoveUserRoles(string userLogin, params string[] roles);
    IList<string> GetUserRoles(string userLogin);
    #endregion

    #region Rights
    IList<string> GetAllRights();
    void AddUserRights(string userLogin, params string[] rights);
    void RemoveUserRights(string userLogin, params string[] rights);
    IList<string> GetUserRights(string userLogin);
    #endregion

    #region Properties
    IEnumerable<Property> GetAllProperties();
    IEnumerable<UserProperty> GetUserProperties(string userLogin);
    void UpdateUserProperties(IEnumerable<UserProperty> properties, string userLogin);
    #endregion
}