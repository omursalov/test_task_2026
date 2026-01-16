namespace TR.Connectors.Api.Responses
{
    public class RightResponse
    {
        public List<RightResponseData> data { get; set; }
        public bool success { get; set; }
        public object errorText { get; set; }
        public int count { get; set; }
    }

    public class RightResponseData
    {
        public Guid id { get; set; }
        public string name { get; set; }
        public object users { get; set; }
    }
}