using System.ComponentModel.DataAnnotations;

namespace NhomPT_codeAPI.DTO
{
    public class LoginModel
    {
        //[Required(ErrorMessage = "Tên người dùng không được để trống")]
        //[RegularExpression(@"[a-zA-Z0-9_]{3,10}$", ErrorMessage = "Đăng nhập không thành công")]
        public string? UserName { get; set; }

        //[Required(ErrorMessage = "Mật khẩu không được để trống")]
        //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W])[\S]{8,}$", ErrorMessage = "Đăng nhập không thành công")]
        public string? Password { get; set; }
    }
}
