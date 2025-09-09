using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Ward
{
    public int WardId { get; set; }

    public string WardName { get; set; } = null!;

    public int DistrictId { get; set; }

    public int? ProvinceId { get; set; }

    public virtual District District { get; set; } = null!;

    public virtual ICollection<Town> Towns { get; set; } = new List<Town>();
}
