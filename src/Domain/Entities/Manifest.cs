using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StarTechTask.Domain.Entities
{
    /// <summary>
    /// AWB Manifest — uçuşa aid paketlərin siyahısı.
    /// ManifestNumber format: AWB-YYYYMMDD-XXXX
    /// </summary>
    public class Manifest
    {
        public int Id { get; set; }

        [Required, MaxLength(30)]
        public string ManifestNumber { get; set; } = null!; // AWB-YYYYMMDD-XXXX (unikal)

        [Required, MaxLength(20)]
        public string FlightNumber { get; set; } = null!;

        [Required, MaxLength(10)]
        public string DepartureAirport { get; set; } = null!; // e.g. GYD

        [Required, MaxLength(10)]
        public string ArrivalAirport { get; set; } = null!; // e.g. IST

        public DateTime DepartureDate { get; set; } // date portion used in manifest number

        public decimal TotalWeight { get; set; } // sum of package weights at creation

        public List<Package> Packages { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedByClientId { get; set; }
    }
}
