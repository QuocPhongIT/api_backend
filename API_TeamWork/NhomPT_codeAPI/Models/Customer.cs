using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Customer
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string? Companyname { get; set; }

    public string? Contactname { get; set; }

    public string? Contacttitle { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public int? Status { get; set; }

    public int? AddressId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

    public virtual Address? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
