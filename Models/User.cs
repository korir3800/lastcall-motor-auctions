// Models/User.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LastCallMotorAuctions.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public required string Username { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public required string Email { get; set; }

        [Required]
        public required string PasswordHash { get; set; }

        [Required]
        [Display(Name = "First Name")]
        [StringLength(50)]
        public required string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public required string LastName { get; set; }

        [Required]
        public string UserType { get; set; } = "Buyer";

        public string PhoneNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public DateTime? LastLogin { get; set; }
        public bool IsVerified { get; set; } = false;
        public string AccountStatus { get; set; } = "Active";
    }
}