using TR.Connector.Tests.Order;
using TR.Connectors.Api.Entities;
using TR.Connectors.Api.Interfaces;

namespace TR.Connector.Tests
{
    [TestCaseOrderer(
    ordererTypeName: "TR.Connector.Tests.Order.PriorityOrderer",
    ordererAssemblyName: "XUnit.Project")]
    public class ConnectorTests
    {
        private readonly IConnector _connector;
        private readonly string connectorString = "url=https://localhost:5001/;login=test;password=test";

        public ConnectorTests()
        {
            _connector = new Connector();

            _connector.Logger = new ConsoleLogger();
            _connector.StartUp(connectorString);
        }

        /// <summary>
        /// Тест создания пользователя
        /// </summary>
        [Fact, TestPriority(1)]
        public void Get_CreateUser_Ok()
        {
            var login = "Login100";

            var user = new User(login, "Password100")
            {
                Properties = new List<UserProperty>()
                {
                    new UserProperty("firstName", "FirstName100"),
                    new UserProperty("lastName", ""),
                    new UserProperty("middleName", ""),
                    new UserProperty("telephoneNumber", ""),
                    new UserProperty("isLead", ""),
                }
            };

            _connector.CreateUser(user);

            var isUser = _connector.IsUserExists(login);

            Assert.True(isUser);
        }

        /// <summary>
        /// Создание пользователя со свойством.
        /// Добавить роль, право.
        /// Получить по логину пользователя роли и права.
        /// Удаление роли и права.
        /// </summary>
        [Fact, TestPriority(2)]
        public void Add_Drop_Roles_And_Rights_Ok()
        {
            var login = "Login7";

            var user = new User(login, "Login7")
            {
                Properties = new List<UserProperty>()
                {
                    new UserProperty("firstName", "FirstName7"),
                    new UserProperty("lastName", ""),
                    new UserProperty("middleName", ""),
                    new UserProperty("telephoneNumber", ""),
                    new UserProperty("isLead", ""),
                }
            };

            _connector.CreateUser(user);

            var isUser = _connector.IsUserExists(login);

            Assert.True(isUser);

            var userRole = "ItRole";
            var userRight = "RequestRight";
            _connector.AddUserRoles(login, userRole);
            _connector.AddUserRights(login, userRight);

            var items = _connector.GetUserRoles(login)
                .Concat(_connector.GetUserRights(login))
                .ToList();

            Assert.NotNull(items.FirstOrDefault(_ => _.Contains(userRole)));
            Assert.NotNull(items.FirstOrDefault(_ => _.Contains(userRight)));

            _connector.RemoveUserRoles(login, userRole);
            _connector.RemoveUserRights(login, userRight);

            items = _connector.GetUserRoles(login)
                .Concat(_connector.GetUserRights(login))
                .ToList();

            Assert.Equal(0, items.Count);
        }

        [Fact, TestPriority(3)]
        public void Get_All_Roles_And_Rights_Ok()
        {
            var login = "Login39";

            var user = new User(login, "Login39")
            {
                Properties = new List<UserProperty>
                {
                }
            };

            _connector.CreateUser(user);

            var isUser = _connector.IsUserExists(login);

            Assert.True(isUser);

            _connector.AddUserRoles("Login39", "ITRole9");
            _connector.AddUserRights("Login39", "RequestRight5");

            var items = _connector.GetAllRoles()
                .Concat(_connector.GetAllRights())
                .ToList();

            Assert.NotNull(items);

            var ItRole9 = items.FirstOrDefault(_ => _ == "ITRole9");
            Assert.Equal("ITRole9", ItRole9);

            var RequestRight5 = items.FirstOrDefault(_ => _ == "RequestRight5");
            Assert.Equal("RequestRight5", RequestRight5);
        }

        [Fact, TestPriority(4)]
        public void Get_Update_User_Properties_Ok()
        {
            var login = "Login89";

            var user = new User(login, "Password100")
            {
                Properties = new List<UserProperty>()
                {
                    new UserProperty("firstName", "FirstName100"),
                    new UserProperty("lastName", ""),
                    new UserProperty("middleName", ""),
                    new UserProperty("telephoneNumber", "777"),
                    new UserProperty("isLead", ""),
                }
            };

            _connector.CreateUser(user);

            var userProperties = _connector.GetUserProperties(login);
            Assert.NotNull(userProperties);

            Assert.Equal("FirstName100", userProperties.FirstOrDefault(_ => _.Key == "firstName").Value);
            Assert.Equal("777", userProperties.FirstOrDefault(_ => _.Key == "telephoneNumber").Value);

            _connector.UpdateUserProperties(new Dictionary<string, string>
            {
                { "firstName", "FirstName13" },
                { "telephoneNumber", "TelephoneNumber13" }
            }, login);

            userProperties = _connector.GetUserProperties(login);
            Assert.NotNull(userProperties);

            Assert.Equal("FirstName13", userProperties.FirstOrDefault(_ => _.Key == "firstName").Value);
            Assert.Equal("TelephoneNumber13", userProperties.FirstOrDefault(_ => _.Key == "telephoneNumber").Value);
        }

        [Fact, TestPriority(5)]
        public void Lock_User_And_Remove_Ok()
        {
            var login = "Login56";
            var password = "test123test";

            var user = new User(login, password)
            {
                Properties = new List<UserProperty>()
                {
                    new UserProperty("isLead", "false"),
                }
            };

            _connector.CreateUser(user);

            var token = _connector.GetAuthToken(login, password);

            Assert.NotNull(token);

            _connector.LockUser(login);

            token = _connector.GetAuthToken(login, password);

            Assert.Null(token);

            _connector.RemoveUser(login);

            var isUser = _connector.IsUserExists(login);

            Assert.False(isUser);
        }
    }
}