namespace NhomPT_codeAPI.Helpers
{
    public class ResponseData
    {
        public bool success { get; set; }
        public string message { get; set; }
        public dynamic data { get; set; }   // object
        public long time { get; set; }
        public string error { get; set; }
        public List<string> errors { get; set; }

        public ResponseData()
        {
            success = true;
            message = "ResponseData is Ok";
            time = new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds(); // Lưu trữ thời gian dưới dạng giây
            error = string.Empty;
            data = null!;
        }
    }
}
