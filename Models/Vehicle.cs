// Models/Vehicle.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace LastCallMotorAuctions.Models
{
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(17)]
        public string VIN { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Make { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Model { get; set; } = string.Empty;

        [Required]
        [Range(1900, 2100)]
        public int Year { get; set; }

        [Required]
        public int Mileage { get; set; }

        public string Color { get; set; } = string.Empty;
        public string BodyType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public string Drivetrain { get; set; } = string.Empty;
        public string EngineSize { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public decimal? MarketValue { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Foreign keys
        public int SellerId { get; set; }
    }
}