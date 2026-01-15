using TR.Connectors.Api.Responses;

namespace TR.Connectors.Api.Requests
{
    public class CreateUserRequest : UserPropertyData
    {
        public string password { get; set; }
    }
}