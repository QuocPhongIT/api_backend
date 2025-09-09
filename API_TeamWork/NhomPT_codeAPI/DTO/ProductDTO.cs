namespace NhomPT_codeAPI.DTO
{
    public class ProductDTO
    {
        public int Id { get; set; }

        public string? Productname { get; set; }

        public int? Categoryid { get; set; }

        public int? Supplierid { get; set; }

        public string? Quantityperunit { get; set; }

        public decimal? Unitprice { get; set; }

        public int? Unitsinstock { get; set; }

        public int? Unitsonorder { get; set; }

        public int? Reorderlevel { get; set; }

        public bool? Discontinued { get; set; }

        public bool IsDeleted { get; set; }

        public int? Status { get; set; }

        public decimal? Weight { get; set; }

        public byte[] Image { get; set; } = null!;
    }
}
