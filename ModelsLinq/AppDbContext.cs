using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProductCategoryAPI.Models
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        // Optional: Only needed if not configured in Program.cs
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //     => optionsBuilder.UseSqlServer("Name=DbConnection");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CategoryId).HasName("PK__Category__19093A0B671AD46C");

                entity.ToTable("Category");

                entity.Property(e => e.CategoryName).HasMaxLength(100); // Assuming it's 'Name' not 'CategoryName'
                entity.Property(e => e.Description).HasMaxLength(250);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId).HasName("PK__Product__B40CC6CDCBFCB093");

                entity.ToTable("Product");

                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.ProductName).HasMaxLength(100); // Assuming it's 'Name' not 'ProductName'

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.CategoryId)
                    .HasConstraintName("FK__Product__Categor__4BAC3F29");
            });

            OnModelCreatingPartial(modelBuilder); // ✅ Custom extension point
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder); // ✅ Optional customization
    }
}
