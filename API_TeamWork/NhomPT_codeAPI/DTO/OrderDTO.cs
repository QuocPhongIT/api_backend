namespace NhomPT_codeAPI.DTO
{
    public class OrderDTO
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
    }
}
