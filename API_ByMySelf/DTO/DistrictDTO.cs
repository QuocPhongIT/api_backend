namespace _1721031008_BT1_4.DTO
{
    public class DistrictDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string DistrictCode { get; set; } = null!;


        public int? Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
