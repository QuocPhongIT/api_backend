using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string? Lastname { get; set; }

    public string? Firstname { get; set; }

    public string? Title { get; set; }

    public DateTime? BirthDatetime { get; set; }

    public DateTime? HireDatetime { get; set; }

    public string? Phone { get; set; }

    public string? Photo { get; set; }

    public string? Photopath { get; set; }

    public int? AddressId { get; set; }

    public bool IsDeleted { get; set; }

    public int? Status { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

    public virtual Address? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
