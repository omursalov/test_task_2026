using Newtonsoft.Json;
using System.Data;
using System.Net.Http.Headers;
using System.Text;
using TR.Connectors.Api.Entities;
using TR.Connectors.Api.Helpers;
using TR.Connectors.Api.Interfaces;
using TR.Connectors.Api.Requests;
using TR.Connectors.Api.Responses;

namespace TR.Connector
{
    public partial class Connector : IConnector
    {
        public ILogger Logger { get; set; }

        private string url = "";
        private string login = "";
        private string password = "";

        private string token = "";

        // Пустой конструктор
        public Connector() { }

        public void StartUp(string connectionString)
        {
            // Парсим строку подключения.
            Logger.Debug("Строка подключения: " + connectionString);
            foreach (var item in connectionString.Split(';'))
            {
                if (item.StartsWith("url")) 
                    url = item.Split('=')[1];
                if (item.StartsWith("login"))
                    login = item.Split('=')[1];
                if (item.StartsWith("password"))
                    password = item.Split('=')[1];
            }

            // Создаем пользователя.
            var user = new User(login, password)
            {
                Properties = new List<UserProperty>()
                {
                    new UserProperty("isLead", "false"),
                }
            };
            CreateUser(user);

            // Проходим аунтификацию на сервере.
            token = GetAuthToken(login, password);
        }

        #region Users
        public bool IsUserExists(string userLogin)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = httpClient.GetAsync($"api/v1/users/all").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var userResponse = JsonConvert.DeserializeObject<UserResponse>(json);
            var user = userResponse.data.FirstOrDefault(_ => _.login == userLogin);

            if (user != null) 
                return true;

            return false;
        }

        public void CreateUser(User user)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var newUser = new CreateUserRequest()
            {
                login = user.Login,
                password = user.HashPassword,

                lastName = user.Properties.FirstOrDefault(
                    p => p.Name.Equals("lastName", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                firstName = user.Properties.FirstOrDefault(
                    p => p.Name.Equals("firstName", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                middleName = user.Properties.FirstOrDefault(
                    p => p.Name.Equals("middleName", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,

                telephoneNumber = user.Properties.FirstOrDefault(
                    p => p.Name.Equals("telephoneNumber", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty,
                isLead = bool.TryParse(user.Properties.FirstOrDefault(
                    p => p.Name.Equals("isLead", StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty, out bool isLeadValue)
                    ? isLeadValue
                    : false,

                status = string.Empty
            };

            var content = new StringContent(JsonConvert.SerializeObject(newUser), UnicodeEncoding.UTF8, "application/json");
            httpClient.PostAsync("api/v1/users/create", content).Wait();
        }

        public void LockUser(string userLogin)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var content = new StringContent(JsonConvert.SerializeObject(new
            {
                login = userLogin
            }), UnicodeEncoding.UTF8, "application/json");
            httpClient.PostAsync("api/v1/users/lock", content).Wait();
        }

        public void RemoveUser(string userLogin)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpClient.DeleteAsync($"api/v1/users/{userLogin}/remove").Wait();
        }

        public string? GetAuthToken(string login, string password)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            var body = new { login, password };
            var content = new StringContent(JsonConvert.SerializeObject(body), UnicodeEncoding.UTF8, "application/json");
            var response = httpClient.PostAsync("api/v1/login", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(json);
            return tokenResponse?.data?.access_token;
        }
        #endregion

        #region Roles
        public IList<string> GetAllRoles()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = httpClient.GetAsync("api/v1/roles/all").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var roleResponse = JsonConvert.DeserializeObject<RoleResponse>(json);

            return roleResponse.data.Select(x => x.name).ToList();
        }

        public void AddUserRoles(string userLogin, params string[] roles)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Проверяем что пользователь не залочен.
            var response = httpClient.GetAsync($"api/v1/users/all").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var userResponse = JsonConvert.DeserializeObject<UserResponse>(json);
            var user = userResponse.data.FirstOrDefault(_ => _.login == userLogin);

            if (user != null && user.status == "Lock")
            {
                Logger.Error($"Пользователь {userLogin} залочен.");
                return;
            }
            else if (user != null && user.status == "Unlock")
            {
                // Назначаем права.
                foreach (var roleName in roles)
                {
                    httpClient.PutAsync($"api/v1/users/{userLogin}/add/roles/{roleName}", null).Wait();
                }
            }
        }

        public void RemoveUserRoles(string userLogin, params string[] roles)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // проверяем что пользователь не залочен.
            var response = httpClient.GetAsync($"api/v1/users/all").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var userResponse = JsonConvert.DeserializeObject<UserResponse>(json);
            var user = userResponse.data.FirstOrDefault(_ => _.login == userLogin);

            if (user != null && user.status == "Lock")
            {
                Logger.Error($"Пользователь {userLogin} залочен.");
                return;
            }
            else if (user != null && user.status == "Unlock")
            {
                // отзываем права.
                foreach (var roleName in roles)
                {
                    httpClient.DeleteAsync($"api/v1/users/{userLogin}/drop/roles/{roleName}").Wait();
                }
            }
        }

        public IList<string> GetUserRoles(string userLogin)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = httpClient.GetAsync($"api/v1/users/{userLogin}/roles").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var roleResponse = JsonConvert.DeserializeObject<RoleResponse>(json);

            return roleResponse.data.Select(x => x.name).ToList();
        }
        #endregion

        #region Rights
        public IList<string> GetAllRights()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = httpClient.GetAsync("api/v1/rights/all").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var rightResponse = JsonConvert.DeserializeObject<RoleResponse>(json);

            return rightResponse.data.Select(x => x.name).ToList();
        }

        public IList<string> GetUserRights(string userLogin)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Получаем права
            var response = httpClient.GetAsync($"api/v1/users/{userLogin}/rights").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var rightResponse = JsonConvert.DeserializeObject<RightResponse>(json);

            return rightResponse.data.Select(x => x.name).ToList();
        }

        public void AddUserRights(string userLogin, params string[] rights)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Проверяем что пользователь не залочен.
            var response = httpClient.GetAsync($"api/v1/users/all").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var userResponse = JsonConvert.DeserializeObject<UserResponse>(json);
            var user = userResponse.data.FirstOrDefault(_ => _.login == userLogin);

            if (user != null && user.status == "Lock")
            {
                Logger.Error($"Пользователь {userLogin} залочен.");
                return;
            }
            else if (user != null && user.status == "Unlock")
            {
                // Назначаем права.
                foreach (var rightName in rights)
                {
                    httpClient.PutAsync($"api/v1/users/{userLogin}/add/rights/{rightName}", null).Wait();
                }
            }
        }

        public void RemoveUserRights(string userLogin, params string[] rights)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // проверяем что пользователь не залочен.
            var response = httpClient.GetAsync($"api/v1/users/all").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var userResponse = JsonConvert.DeserializeObject<UserResponse>(json);
            var user = userResponse.data.FirstOrDefault(_ => _.login == userLogin);

            if (user != null && user.status == "Lock")
            {
                Logger.Error($"Пользователь {userLogin} залочен.");
                return;
            }
            else if (user != null && user.status == "Unlock")
            {
                // отзываем права.
                foreach (var rightName in rights)
                {
                    httpClient.DeleteAsync($"api/v1/users/{userLogin}/drop/rights/{rightName}").Wait();
                }
            }
        }
        #endregion

        #region Properties
        public IDictionary<string, string> GetUserProperties(string userLogin)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = httpClient.GetAsync($"api/v1/users/{userLogin}").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var userResponse = JsonConvert.DeserializeObject<UserPropertyResponse>(json);

            var user = userResponse.data ?? throw new NullReferenceException($"Пользователь {userLogin} не найден");

            if (user.status == "Lock")
                throw new Exception($"Невозможно получить свойства, пользователь {userLogin} залочен");

            return UserPropertyHelper.GetDict(userResponse.data);
        }

        public void UpdateUserProperties(IDictionary<string, string> properties, string userLogin)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = httpClient.GetAsync($"api/v1/users/{userLogin}").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var userResponse = JsonConvert.DeserializeObject<UserPropertyResponse>(json);

            var user = userResponse.data ?? throw new NullReferenceException($"Пользователь {userLogin} не найден");
            if (user.status == "Lock")
                throw new Exception($"Невозможно обновить свойства, пользователь {userLogin} залочен");

            user.Merge(properties);
            var content = new StringContent(JsonConvert.SerializeObject(user), UnicodeEncoding.UTF8, "application/json");
            httpClient.PutAsync("api/v1/users/edit", content).Wait();
        }
        #endregion
    }
}