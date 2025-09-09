using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _1721031008_BT1_4.DTO;

public partial class AccountDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "*")]
    //[RegularExpression( @"[a-zA-Z0-9_]{3,10}$", ErrorMessage = "**")]

    public string? UserName { get; set; }

    [Required(ErrorMessage = "*")]
    //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W])[\S]{8,}$", ErrorMessage = "*")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "*")]
    [EmailAddress(ErrorMessage = "**")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "*")]
    //[RegularExpression(@"^\d[10}$", ErrorMessage = "**")]
    public string? Phone { get; set; }

    public int? ImageId { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public int Status { get; set; }
}
