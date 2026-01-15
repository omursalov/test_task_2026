namespace TR.Connectors.Api.Responses
{
    public class UserPropertyResponse
    {
        public UserPropertyData data { get; set; }
        public bool success { get; set; }
        public object errorText { get; set; }
        public int count { get; set; }
    }

    public class UserPropertyData
    {
        public string lastName { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string telephoneNumber { get; set; }
        public bool isLead { get; set; }
        public string login { get; set; }
        public string status { get; set; }
    }

    public class CreateUSerDTO : UserPropertyData
    {
        public string password { get; set; }
    }
}