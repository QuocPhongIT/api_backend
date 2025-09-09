using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Supplier
{
    public int Id { get; set; }

    public string? Companyname { get; set; }

    public string? Contactname { get; set; }

    public string? Contacttitle { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Homepage { get; set; }

    public bool IsDeleted { get; set; }

    public int? Status { get; set; }

    public int? AddressId { get; set; }

    public virtual Address? Address { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
