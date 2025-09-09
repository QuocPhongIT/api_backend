using System.ComponentModel.DataAnnotations;

namespace _1721031008_BT1_4.DTO
{
    public class LoginModel
    {
        [Required(ErrorMessage = "*")]
        //[RegularExpression(@"[a-zA-Z0-9_]{3,10}$", ErrorMessage = "**")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "*")]
        //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W])[\S]{8,}$", ErrorMessage = "*")]
        public string? Password { get; set; }
    }
}
