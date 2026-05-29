using Microsoft.EntityFrameworkCore;
using ReleaseNote_API.Model;

namespace ReleaseNote_API.Data
{
    public class ReleaseNoteDbContext : DbContext
    {
        public ReleaseNoteDbContext(
            DbContextOptions<ReleaseNoteDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // =========================================
            // CCF → Ticket Mapping
            // =========================================

            modelBuilder.Entity<Ccfdetail>()
                .HasOne(c => c.Ticket)
                .WithMany(t => t.Ccfdetails)
                .HasForeignKey(c => c.TicketId)
                .HasPrincipalKey(t => t.TicketID);

            // =========================================
            // Server → Client Mapping
            // =========================================

            modelBuilder.Entity<Server>()
                .HasOne(s => s.Client)
                .WithMany(c => c.ServerDetails)
                .HasPrincipalKey(c => c.ClientID)
                .HasForeignKey(s => s.ClientID);

            // =========================================
            // Mapping Table Name
            // =========================================

            modelBuilder.Entity<ApplicationMapp>()
                .ToTable("CCFApplicationMapping");

            base.OnModelCreating(modelBuilder);
        }

        // =========================================
        // TABLES
        // =========================================

        public virtual DbSet<ApplicationDetails> ApplicationDetails { get; set; }

        public virtual DbSet<TicketDetail> TicketDetails { get; set; }

        public virtual DbSet<Ccfdetail> Ccfdetails { get; set; }

        public virtual DbSet<ClientDetail> ClientDetails { get; set; }

        public virtual DbSet<Server> ServerDetails { get; set; }

        public DbSet<ApplicationMapp> CCFApplicationMappings { get; set; }
    }
}