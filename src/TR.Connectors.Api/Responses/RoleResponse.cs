namespace TR.Connectors.Api.Responses
{
    public class RoleResponse
    {
        public List<RoleResponseData> data { get; set; }
        public bool success { get; set; }
        public object errorText { get; set; }
        public int count { get; set; }
    }

    public class RoleResponseData
    {
        public Guid id { get; set; }
        public string name { get; set; }
        public string corporatePhoneNumber { get; set; }
    }

    /*public class RightResponseData
    {
        public int id { get; set; }
        public string name { get; set; }
        public object users { get; set; }
    }*/
}