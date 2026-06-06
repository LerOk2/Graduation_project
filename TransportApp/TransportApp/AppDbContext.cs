using Microsoft.EntityFrameworkCore;
using TransportApp.Models;

namespace TransportApp
{
    public class AppDbContext : DbContext
    {
        // === ВСЕ DbSet ===
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Cargo> Cargos { get; set; } = null!;
        public DbSet<Terminal> Terminals { get; set; } = null!;
        public DbSet<Counterparty> Counterparties { get; set; } = null!;
        public DbSet<TransportTariff> TransportTariffs { get; set; } = null!;
        public DbSet<Packaging> Packagings { get; set; } = null!;
        public DbSet<Insurance> Insurances { get; set; } = null!;
        public DbSet<Transport> Transports { get; set; } = null!;
        public DbSet<Car> Cars { get; set; } = null!;
        public DbSet<Driver> Drivers { get; set; } = null!;
        public DbSet<WorkAct> WorkActs { get; set; } = null!;
        public DbSet<TransferAct> TransferActs { get; set; } = null!;
        public DbSet<Contract> Contracts { get; set; } = null!;
        public DbSet<Waybill> Waybills { get; set; } = null!;

        // НОВАЯ СТРОКА
        public DbSet<CarDriverAssignment> CarDriverAssignments { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var conn = "Host=localhost;Port=5432;Database=transport_server;Username=postgres;Password=1111;Pooling=true;SSL Mode=Disable";
            options.UseNpgsql(conn);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            modelBuilder.Entity<Car>().ToTable("cars");
            modelBuilder.Entity<Cargo>().ToTable("cargos");
            modelBuilder.Entity<Transport>().ToTable("transports");
            modelBuilder.Entity<Waybill>().ToTable("waybills");
            modelBuilder.Entity<Driver>().ToTable("drivers");
            modelBuilder.Entity<CarDriverAssignment>().ToTable("CarDriverAssignments");


            // === Transport → Sender, Receiver, Terminals, etc. ===
            modelBuilder.Entity<Transport>()
                .HasOne(t => t.Sender)
                .WithMany()
                .HasForeignKey(t => t.senderid);

            modelBuilder.Entity<Transport>()
                .HasOne(t => t.Receiver)
                .WithMany()
                .HasForeignKey(t => t.receiverid);

            modelBuilder.Entity<Transport>()
                .HasOne(t => t.DepartureTerminal)
                .WithMany()
                .HasForeignKey(t => t.departureterminalid);

            modelBuilder.Entity<Transport>()
                .HasOne(t => t.DestinationTerminal)
                .WithMany()
                .HasForeignKey(t => t.destinationterminalid);

            modelBuilder.Entity<Transport>()
                .HasOne(t => t.Packaging)
                .WithMany()
                .HasForeignKey(t => t.packagingid);

            modelBuilder.Entity<Transport>()
                .HasOne(t => t.Insurance)
                .WithMany()
                .HasForeignKey(t => t.insuranceid);

            modelBuilder.Entity<Transport>()
                .HasOne(t => t.Car)
                .WithMany()
                .HasForeignKey(t => t.carid);

            modelBuilder.Entity<Transport>()
                .HasOne(t => t.Driver)
                .WithMany()
                .HasForeignKey(t => t.driverid);

            // === WorkAct, TransferAct, Contract ===
            modelBuilder.Entity<WorkAct>()
                .HasOne(wa => wa.Transport)
                .WithMany()
                .HasForeignKey(wa => wa.transportid);

            modelBuilder.Entity<WorkAct>()
                .HasOne(wa => wa.Counterparty)
                .WithMany()
                .HasForeignKey(wa => wa.counterpartyid);

            modelBuilder.Entity<TransferAct>()
                .HasOne(ta => ta.Transport)
                .WithMany()
                .HasForeignKey(ta => ta.transportid);

            modelBuilder.Entity<TransferAct>()
                .HasOne(ta => ta.Counterparty)
                .WithMany()
                .HasForeignKey(ta => ta.counterpartyid);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Counterparty)
                .WithMany()
                .HasForeignKey(c => c.counterpartyid);

            // === НОВЫЕ СВЯЗИ: Transport → Cargo, Waybill → Cargo, Car → CarDriverAssignment ===

            modelBuilder.Entity<Transport>()
                .HasMany(t => t.Cargos)
                .WithOne()
                .HasForeignKey(c => c.transportid)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Waybill>()
                .HasMany(w => w.Cargos)
                .WithOne()
                .HasForeignKey(c => c.waybillid)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<CarDriverAssignment>(entity =>
            {
                entity.HasKey(cda => cda.id);

                entity.HasOne(cda => cda.Car)
                      .WithMany(c => c.CarDriverAssignments)
                      .HasForeignKey(cda => cda.carid)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cda => cda.Driver)
                      .WithMany()
                      .HasForeignKey(cda => cda.driverid)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(cda => cda.carid).IsUnique();
            });
        }
    }
}