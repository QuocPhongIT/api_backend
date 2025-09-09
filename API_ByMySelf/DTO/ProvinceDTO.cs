namespace _1721031008_BT1_4.DTO
{
    public class ProvinceDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string ProvinceCode { get; set; } = null!;

        public decimal? AxisMeridian { get; set; }


        public int? Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
