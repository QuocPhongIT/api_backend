using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Category
{
    public int Id { get; set; }

    public string? Categoryname { get; set; }

    public bool IsDeleted { get; set; }

    public string? Description { get; set; }

    public string? Picture { get; set; }

    public int? Status { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
