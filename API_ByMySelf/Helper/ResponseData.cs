namespace _1721031008_BT1_4.Helper
{
    public class ResponseData
    {
        public bool success { get; set; }
        public string message { get; set; }
        public dynamic data { get; set; }   // object
        public long time { get; set; }
        public string error { get; set; }

        public ResponseData()
        {
            success = true;
            message = "ResponseData is Ok";
            time = new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds(); // Lưu trữ thời gian dưới dạng giây
            error = string.Empty;
            data = null!;
        }
    }
    public class ResponseAPI<T>
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; }

        public ResponseAPI(bool success, string message, T data)
        {
            Success = success;
            Message = message;
            Data = data;
        }
    }



    //public class ResponseAPI<T>
    //{
    //    public bool Success { get; set; } = false;
    //    public string Message { get; set; } = string.Empty;
    //    public T Data { get; set; }

    //    public ResponseAPI(bool success, string message, T data)
    //    {
    //        Success = success;
    //        Message = message;
    //        Data = data;
    //    }
    //}

    //public class ResponseData<T>
    //{
    //    public int ResponseCode { get; set; }
    //    public string Result { get; set; }
    //    public string ErrorMessage { get; set; }
    //    public T Data { get; set; }

    //    public ResponseData(int responseCode, string result, string errorMessage, T data)
    //    {
    //        ResponseCode = responseCode;
    //        Result = result;
    //        ErrorMessage = errorMessage;
    //        Data = data;
    //    }
    //}

}
