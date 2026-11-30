using Microsoft.EntityFrameworkCore;
using WebAPI.Entities;

namespace WebAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; } = null!;

        public DbSet<Cashier> Cashiers { get; set; } = null!;

        public DbSet<Client> Clients { get; set; } = null!;

        public DbSet<Product> Products { get; set; } = null!;

        public DbSet<Order> Orders { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Role");

                entity.HasKey(r => r.Id);

                entity.Property(r => r.Name)
                    .HasMaxLength(50)
                    .IsRequired();
            });

            // Cashier
            modelBuilder.Entity<Cashier>(entity =>
            {
                entity.ToTable("Cashier");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.Lastname)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(c => c.Firstname)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(c => c.Surname)
                    .HasMaxLength(50);

                entity.Property(c => c.Login)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(c => c.Login)
                    .IsUnique();

                entity.Property(c => c.PasswordHash)
                    .HasColumnName("Password")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasOne(c => c.Role)
                    .WithMany(r => r.Cashiers)
                    .HasForeignKey(c => c.IdRole)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Client
            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("Client");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.Lastname)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(c => c.Firstname)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(c => c.Surname)
                    .HasMaxLength(50);

                entity.Property(c => c.Email)
                    .HasMaxLength(100);

                entity.Property(c => c.Phone)
                    .HasMaxLength(20)
                    .IsRequired();
            });

            // Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product");

                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                    .IsRequired();

                entity.Property(p => p.Amount)
                    .IsRequired();

                entity.Property(p => p.Sum)
                    .HasPrecision(18, 2)
                    .IsRequired();

                entity.Property(p => p.Photo)
                    .HasColumnType("longblob")
                    .IsRequired();

                entity.Property(p => p.Description)
                    .IsRequired();
            });

            // Order
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");

                entity.HasKey(o => o.Id);

                entity.HasOne(o => o.Client)
                    .WithMany(c => c.Orders)
                    .HasForeignKey(o => o.Id_Clients)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Cashier)
                    .WithMany()
                    .HasForeignKey(o => o.Id_Cashier)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Product)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(o => o.Id_Product)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(o => o.Date_Order)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}