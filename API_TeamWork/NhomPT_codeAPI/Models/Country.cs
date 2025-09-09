using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Country
{
    public int CountryId { get; set; }

    public string CountryName { get; set; } = null!;

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    public virtual ICollection<Province> Provinces { get; set; } = new List<Province>();
}
