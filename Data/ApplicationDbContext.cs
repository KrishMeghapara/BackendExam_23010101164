using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Reflection.Emit;
using Backend.Models;
using Microsoft.EntityFrameworkCore;


namespace Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
            
        public DbSet<users> users { get; set; }
        public DbSet<roles> roles { get; set; }
        public DbSet<tickets> tickets { get; set; }
        public DbSet<ticket_comments> ticket_comments { get; set; }
        public DbSet<ticket_status_logs> ticket_status_logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ticket -> User (CreatedBy)
            modelBuilder.Entity<tickets>()
                .HasOne(t => t.CreatedByUser)
                .WithMany(u => u.CreatedTickets)
                .HasForeignKey(t => t.createdBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket -> User (AssignedTo)
            modelBuilder.Entity<tickets>()
                .HasOne(t => t.AssignedToUser)
                .WithMany(u => u.AssignedTickets)
                .HasForeignKey(t => t.assignedTo)
                .OnDelete(DeleteBehavior.SetNull);

            // TicketComment relationships
            modelBuilder.Entity<ticket_comments>()
                .HasOne(tc => tc.tickets)
                .WithMany(t => t.Comments)
                .HasForeignKey(tc => tc.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ticket_comments>()
                .HasOne(tc => tc.users)
                .WithMany(u => u.Comments)
                .HasForeignKey(tc => tc.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // TicketStatusLog relationships
            modelBuilder.Entity<ticket_status_logs>()
                .HasOne(tsl => tsl.tickets)
                .WithMany(t => t.StatusLogs)
                .HasForeignKey(tsl => tsl.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ticket_status_logs>()
                .HasOne(tsl => tsl.ChangedByUser)
                .WithMany(u => u.StatusLogs)
                .HasForeignKey(tsl => tsl.ChangedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // User -> Role
            modelBuilder.Entity<users>()
                .HasOne(u => u.roles)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.role_id)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
