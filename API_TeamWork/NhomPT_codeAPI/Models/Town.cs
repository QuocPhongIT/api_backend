using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Town
{
    public int TownId { get; set; }

    public string TownName { get; set; } = null!;

    public int WardId { get; set; }

    public virtual Ward Ward { get; set; } = null!;
}
