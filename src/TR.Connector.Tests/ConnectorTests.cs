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
        private readonly string connectorString = "url=https://localhost:5001/;login=login;password=password";

        public ConnectorTests()
        {
            _connector = new Connector();

            _connector.Logger = new ConsoleLogger();
            _connector.StartUp(connectorString);
        }

        [Fact, TestPriority(1)]
        public void Get_CreateUser_Ok()
        {
            var login = "Login100";

            var isUser = _connector.IsUserExists(login);

            if (!isUser)
            {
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

                isUser = _connector.IsUserExists(login);
            }

            Assert.True(isUser);
        }

        [Fact, TestPriority(2)]
        public void Add_Drop_Permissions_Ok()
        {
            var login = "Login7";

            var isUser = _connector.IsUserExists(login);

            if (!isUser)
            {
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

                isUser = _connector.IsUserExists(login);
            }

            Assert.True(isUser);

            var userRole = "ItRole";
            var userRight = "RequestRight";
            _connector.AddUserPermissions(login, new List<string>() { userRole, userRight });

            var userPermissions = _connector.GetUserPermissions(login).ToList();
            Assert.NotNull(userPermissions.FirstOrDefault(_ => _.Contains(userRole)));
            Assert.NotNull(userPermissions.FirstOrDefault(_ => _.Contains(userRight)));

            _connector.RemoveUserPermissions(login, new List<string>() { userRole, userRight });

            userPermissions = _connector.GetUserPermissions(login).ToList();
            Assert.Null(userPermissions.FirstOrDefault(_ => _.Contains(userRole)));
            Assert.Null(userPermissions.FirstOrDefault(_ => _.Contains(userRight)));
        }

        [Fact, TestPriority(3)]
        public void Get_CreatePermission_Ok()
        {
            var login = "Login100";

            var isUser = _connector.IsUserExists(login);

            if (isUser)
            {
                Assert.True(isUser);
            }
            else
            {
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

                isUser = _connector.IsUserExists(login);
                Assert.True(isUser);
            }
        }

        [Fact, TestPriority(4)]
        public void GetAllPermissions_Ok()
        {
            var permissions = _connector.GetAllPermissions();
            Assert.NotNull(permissions);

            var ItRole9 = permissions.FirstOrDefault(_ => _.Name == "ITRole9");
            Assert.Equal("ItRole9", ItRole9.Name);

            var RequestRight5 = permissions.FirstOrDefault(_ => _.Name == "RequestRight5");
            Assert.Equal("RequestRight5", RequestRight5.Name);
        }

        [Fact, TestPriority(5)]
        public void GetUserPermissions_Ok()
        {
            var login = "Login3";
            var permissions = _connector.GetUserPermissions(login).ToList();

            Assert.NotNull(permissions);
            Assert.NotNull(permissions.FirstOrDefault(_ => _.Contains("ItRole")));
            Assert.NotNull(permissions.FirstOrDefault(_ => _.Contains("RequestRight")));
        }

        [Fact, TestPriority(7)]
        public void GetAllProperties_Ok()
        {
            var allProperties = _connector.GetAllProperties();

            Assert.NotNull(allProperties);
            Assert.NotNull(allProperties.FirstOrDefault(_ => _.Name.Contains("isLead")));
        }

        [Fact, TestPriority(8)]
        public void Get_UpdateUserProperties_Ok()
        {
            var login = "Login3";
            var userProperties = _connector.GetUserProperties(login);
            Assert.NotNull(userProperties);

            Assert.Equal("FirstName3", userProperties.FirstOrDefault(_ => _.Name == "firstName").Value);
            Assert.Equal("TelephoneNumber3", userProperties.FirstOrDefault(_ => _.Name == "telephoneNumber").Value);

            var userProps = new List<UserProperty>()
            {
                new UserProperty("firstName", "FirstName13"),
                new UserProperty("telephoneNumber", "TelephoneNumber13"),
            };
            _connector.UpdateUserProperties(userProps, login);


            userProperties = _connector.GetUserProperties(login);
            Assert.NotNull(userProperties);

            Assert.Equal("FirstName13", userProperties.FirstOrDefault(_ => _.Name == "firstName").Value);
            Assert.Equal("TelephoneNumber13", userProperties.FirstOrDefault(_ => _.Name == "telephoneNumber").Value);
        }
    }
}