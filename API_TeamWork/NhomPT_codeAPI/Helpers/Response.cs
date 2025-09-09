namespace NhomPT_codeAPI.Helpers
{
    public class Responses<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; } // Chỉnh sửa ở đây
        public int? TotalRecords { get; set; }
        public string Token { get; set; }
    }
}
