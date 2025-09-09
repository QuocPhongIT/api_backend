using System;
using System.Collections.Generic;

namespace NhomPT_codeAPI.Models;

public partial class Order
{
    public int Id { get; set; }

    public int? CustomerId { get; set; }

    public int? EmployeeId { get; set; }

    public DateTime? OrderDatetime { get; set; }

    public DateTime? RequiredDatetime { get; set; }

    public DateTime? ShippedDatetime { get; set; }

    public int? ShipId { get; set; }

    public decimal? Freight { get; set; }

    public int? Shipaddress { get; set; }

    public bool IsDeleted { get; set; }

    public int? Status { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual Shipper? Ship { get; set; }

    public virtual Address? ShipaddressNavigation { get; set; }
}
