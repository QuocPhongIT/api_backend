namespace NhomPT_codeAPI.DTO
{
    public class DistrictDTO
    {
        public int DistrictId { get; set; }
        public string DistrictName { get; set; } = null!;
        public int ProvinceId { get; set; } // ID của tỉnh mà huyện thuộc về
    }
}
