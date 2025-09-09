using System;
using System.Collections.Generic;

namespace _1721031008_BT1_4.DTO;

public partial class AddressDTO
{
    public int Id { get; set; }

    public string? AddressText { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public string? Notes { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public int? Status { get; set; }
}
