namespace TR.Connectors.Api.Responses
{
    public class RightResponse
    {
        public IList<RoleRightResponseItem> data { get; set; }
        public bool success { get; set; }
        public string errorText { get; set; }
        public int count { get; set; }

        public RightResponse()
        {
            data = new List<RoleRightResponseItem>();
        }
    }
}