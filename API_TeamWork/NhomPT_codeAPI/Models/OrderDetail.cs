using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class OrderDetail
{
    public int ProductId { get; set; }

    public int OrderId { get; set; }

    public decimal? Unitprice { get; set; }

    public int? Quantity { get; set; }

    public decimal? Discount { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
