// Models/Auction.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace LastCallMotorAuctions.Models
{
    public class Auction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; }

        [Required]
        [Display(Name = "Start Time")]
        public DateTime StartTime { get; set; }

        [Required]
        [Display(Name = "End Time")]
        public DateTime EndTime { get; set; }

        [Display(Name = "Current Bid")]
        public decimal CurrentBid { get; set; } = 0;

        [Display(Name = "Starting Bid")]
        public decimal StartingBid { get; set; }

        [Display(Name = "Reserve Price")]
        public decimal? ReservePrice { get; set; }

        [Display(Name = "Buy It Now Price")]
        public decimal? BuyItNowPrice { get; set; }

        [Required]
        [Display(Name = "Auction Type")]
        public string AuctionType { get; set; } // "Timed", "Live", "Reserve", "No Reserve"

        [Display(Name = "Status")]
        public string Status { get; set; } = "Scheduled"; // Scheduled, Live, Ended, Cancelled

        public int? WinningBidderId { get; set; }
        public User WinningBidder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public ICollection<Bid> Bids { get; set; }
    }
}