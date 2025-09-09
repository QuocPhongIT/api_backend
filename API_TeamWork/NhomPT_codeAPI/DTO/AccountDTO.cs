using System;
using System.ComponentModel.DataAnnotations;

namespace NhomPT_codeAPI.DTO
{
    public class AccountDTO
    {
        public int Id { get; set; }

        public string Username { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Role { get; set; }

        public int? Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }
    }
}
