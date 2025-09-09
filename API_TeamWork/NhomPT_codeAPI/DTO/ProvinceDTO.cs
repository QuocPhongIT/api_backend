namespace NhomPT_codeAPI.DTO
{
    public class ProvinceDTO
    {
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; } = null!;
        public int CountryId { get; set; } // ID của quốc gia mà tỉnh thuộc về
    }
}
