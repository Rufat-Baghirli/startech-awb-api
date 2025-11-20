using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarTechTask.Domain.Entities
{
    /// <summary>
    /// Paket məlumatları.
    /// TrackingNumber backend tərəfindən generasiya olunur (UR12345678).
    /// </summary>
    public class Package
    {
        public int Id { get; set; }

        [Required]
        [Range(0.001, 10000)]
        public decimal Weight { get; set; }

        [Required]
        [Range(0.0, 10000)]
        public decimal Length { get; set; }

        [Required]
        [Range(0.0, 10000)]
        public decimal Width { get; set; }

        [Required]
        [Range(0.0, 10000)]
        public decimal Height { get; set; }

        [Required, MaxLength(200)]
        public string SenderName { get; set; } = null!;

        [Required, MaxLength(200)]
        public string ReceiverName { get; set; } = null!;

        [Required, MaxLength(1000)]
        public string ReceiverAddress { get; set; } = null!;

        [Required, MaxLength(20)]
        public string TrackingNumber { get; set; } = null!; // UR12345678 (unikal)

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedByClientId { get; set; }

        public int? ManifestId { get; set; }
        public Manifest? Manifest { get; set; }
    }
}
