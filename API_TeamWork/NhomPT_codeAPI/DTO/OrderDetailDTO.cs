namespace NhomPT_codeAPI.DTO
{
    public class OrderDetailDTO
    {
        public int ProductId { get; set; }

        public int OrderId { get; set; }

        public decimal? Unitprice { get; set; }

        public int? Quantity { get; set; }

        public decimal? Discount { get; set; }

        public bool IsDeleted { get; set; }
    }
}
