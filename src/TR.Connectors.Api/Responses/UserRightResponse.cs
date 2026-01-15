namespace TR.Connectors.Api.Responses
{
    public class UserRightResponse
    {
        public List<RightResponseData> data { get; set; }
        public bool success { get; set; }
        public object errorText { get; set; }
        public int count { get; set; }
    }
}