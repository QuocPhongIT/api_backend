using System;
using System.Collections.Generic;

namespace _1721031008_BT1_4.DTO;

public partial class OrderDTO
{
    public int Id { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateTime? RequiredDate { get; set; }

    public DateTime? ShippedDate { get; set; }


    public decimal? Freight { get; set; }

    public string? ShipAddress { get; set; }

    public int? Status { get; set; }
}
