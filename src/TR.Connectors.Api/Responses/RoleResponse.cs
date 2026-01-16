namespace TR.Connectors.Api.Responses
{
    public class RoleResponse
    {
        public List<RoleRightResponseItem> data { get; set; }
        public bool success { get; set; }
        public string errorText { get; set; }
        public int count { get; set; }

        public RoleResponse()
        {
            data = new List<RoleRightResponseItem>();
        }
    }
}