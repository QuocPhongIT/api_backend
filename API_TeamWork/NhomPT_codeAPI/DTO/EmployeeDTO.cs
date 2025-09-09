namespace NhomPT_codeAPI.DTO
{
    public class EmployeeDTO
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
    }
}
