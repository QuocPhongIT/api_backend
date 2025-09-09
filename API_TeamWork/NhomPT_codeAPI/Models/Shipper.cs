using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Shipper
{
    public int Id { get; set; }

    public string? Companyname { get; set; }

    public string? Phone { get; set; }

    public bool IsDeleted { get; set; }

    public int? Status { get; set; }

    public int? AddressId { get; set; }

    public virtual Address? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
