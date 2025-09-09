using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class RefreshToken
{
    public int Id { get; set; }

    public string JwtId { get; set; } = null!;

    public string Token { get; set; } = null!;

    public DateTime Expires { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int AccountId { get; set; }

    public bool IsUsed { get; set; }

    public bool IsRevoked { get; set; }

    public virtual Account Account { get; set; } = null!;
}
