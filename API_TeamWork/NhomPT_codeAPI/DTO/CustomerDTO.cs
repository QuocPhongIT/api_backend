namespace NhomPT_codeAPI.DTO
{
    public class CustomerDTO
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
    }
}
