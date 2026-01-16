namespace TR.Connectors.Api.Responses
{
    public class RightResponse
    {
        public IList<RightResponseData> data { get; set; }
        public bool success { get; set; }
        public object errorText { get; set; }
        public int count { get; set; }

        public RightResponse()
        {
            data = new List<RightResponseData>();
        }
    }

    public class RightResponseData
    {
        public Guid id { get; set; }
        public string name { get; set; }
    }
}