// Models/Bid.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace LastCallMotorAuctions.Models
{
    public class Bid
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AuctionId { get; set; }
        public Auction Auction { get; set; }

        [Required]
        public int BidderId { get; set; }
        public User Bidder { get; set; }

        [Required]
        [Range(0.01, 1000000)]
        public decimal BidAmount { get; set; }

        public DateTime BidTime { get; set; } = DateTime.Now;

        public bool IsWinningBid { get; set; } = false;
    }
}