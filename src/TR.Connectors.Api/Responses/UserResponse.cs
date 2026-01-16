namespace TR.Connectors.Api.Responses
{
    public class UserResponse
    {
        public Guid Id { get; set; }
        public List<UserResponseData> data { get; set; }
        public bool success { get; set; }
        public object errorText { get; set; }
        public int count { get; set; }
    }

    public class UserResponseData
    {
        public Guid Id { get; set; }
        public string login { get; set; }
        public string status { get; set; }
    }
}