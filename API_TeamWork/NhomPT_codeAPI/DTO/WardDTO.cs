namespace NhomPT_codeAPI.DTO
{
    public class WardDTO
    {
        public int WardId { get; set; }
        public string WardName { get; set; } = null!;
        public int DistrictId { get; set; } // ID của huyện mà xã thuộc về
    }
}
