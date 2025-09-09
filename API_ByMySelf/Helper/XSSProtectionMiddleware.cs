
namespace _1721031008_BT1_4.Helper
{
    public class XSSProtectionMiddleware
    {
        private readonly RequestDelegate _next;

        public XSSProtectionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Gọi middleware tiếp theo trong chuỗi
            await _next(context);

            // Vệ sinh nội dung phản hồi (ví dụ, nội dung HTML)
            if (context.Response.ContentType != null && context.Response.ContentType.Contains("text/html"))
            {
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                var responseBody = await new StreamReader(context.Response.Body).ReadToEndAsync();
                var sanitizedResponseBody = Sanitize(responseBody);
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                await context.Response.WriteAsync(sanitizedResponseBody);
            }
        }

        private string Sanitize(string input)
        {
            // Ví dụ đơn giản: Thay thế thẻ <script> bằng chuỗi rỗng
            return input.Replace("<script>", "").Replace("</script>", "");
        }
    }
}
