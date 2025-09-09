namespace NhomPT_codeAPI.DTO
{
    public class CategoryDTO
    {
        public int Id { get; set; }

        public string? Categoryname { get; set; }

        public bool IsDeleted { get; set; }

        public string? Description { get; set; }

        public string? Picture { get; set; }

        public int? Status { get; set; }
    }
}
