// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using LastCallMotorAuctions.Models;

namespace LastCallMotorAuctions.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Auction> Auctions => Set<Auction>();
        public DbSet<Bid> Bids => Set<Bid>();
    }
}