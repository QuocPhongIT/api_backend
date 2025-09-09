namespace NhomPT_codeAPI.DTO
{
    public class ShipperDTO
    {
        public int Id { get; set; }

        public string? Companyname { get; set; }

        public string? Phone { get; set; }

        public bool IsDeleted { get; set; }

        public int? Status { get; set; }

        public int? AddressId { get; set; }
    }
}
