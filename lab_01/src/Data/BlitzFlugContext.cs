using BlitzFlug.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Diagnostics;

namespace BlitzFlug.Data
{
    public class BlitzFlugContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Plane> Planes { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<TicketService> TicketsServices { get; set; }

        public BlitzFlugContext(DbContextOptions<BlitzFlugContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Ticket>()
            //    .HasMany(e => e.Services)
            //    .WithMany(e => e.Tickets)
            //    .UsingEntity(
            //        "TicketsServices",
            //        l => l.HasOne(typeof(Service)).WithMany().HasForeignKey("ServiceId").HasPrincipalKey(nameof(Service.Id)),
            //        r => r.HasOne(typeof(Ticket)).WithMany().HasForeignKey("TicketId").HasPrincipalKey(nameof(Ticket.Id)),
            //        j => j.HasKey("TicketId", "ServiceId"));
            //modelBuilder.Entity<Service>()
            //    .HasMany(e => e.Tickets)
            //    .WithMany(e => e.Services)
            //    .UsingEntity(
            //        "TicketsServices",
            //        l => l.HasOne(typeof(Service)).WithMany().HasForeignKey("ServiceId").HasPrincipalKey(nameof(Service.Id)),
            //        r => r.HasOne(typeof(Ticket)).WithMany().HasForeignKey("TicketId").HasPrincipalKey(nameof(Ticket.Id)),
            //        j => j.HasKey("TicketId", "ServiceId"));
            modelBuilder.Entity<Order>()
                .HasOne<User>(s => s.User)
                .WithMany(g => g.Orders)
                .HasForeignKey(s => s.UserId);
            modelBuilder.Entity<Ticket>()
                .HasOne<Flight>(s => s.Flight)
                .WithMany(g => g.Tickets)
                .HasForeignKey(s => s.FlightId);
            modelBuilder.Entity<Ticket>()
                .HasOne<Order>(s => s.Order)
                .WithMany(g => g.Tickets)
                .HasForeignKey(s => s.OrderId);
            modelBuilder.Entity<TicketService>()
                .HasKey(c => new { c.TicketId, c.ServiceId });
        }
    }
}
