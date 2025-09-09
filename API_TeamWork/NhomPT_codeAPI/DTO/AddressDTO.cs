namespace NhomPT_codeAPI.DTO
{
    public class AddressDTO
    {
        public int Id { get; set; }

        public string? AddressText { get; set; }

        public int? CountryId { get; set; }

        public int? ProvinceId { get; set; }

        public int? DistrictId { get; set; }

        public int? WardId { get; set; }

        public int? TownId { get; set; }

        public int? Status { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string? Notes { get; set; }

        public bool IsDeleted { get; set; }
    }
}
