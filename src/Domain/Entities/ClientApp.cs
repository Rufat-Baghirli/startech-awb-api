using System;
using System.ComponentModel.DataAnnotations;

namespace StarTechTask.Domain.Entities
{
    /// <summary>
    /// API istifadəçilərini (client credentials) təmsil edir.
    /// ClientSecret serverdə hash şəklində saxlanmalıdır.
    /// </summary>
    public class ClientApp
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(150)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(100)]
        public string ClientId { get; set; } = null!; // publik identifikator (unikal)

        [Required]
        public string ClientSecretHash { get; set; } = null!; // PBKDF2/bcrypt hash

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
