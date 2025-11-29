using Microsoft.EntityFrameworkCore;
using ShoppingMartAPI.Models;

namespace ShoppingMartAPI.Data
{
    public class ShoppingMartDbContext : DbContext
    {
        public ShoppingMartDbContext(DbContextOptions<ShoppingMartDbContext> options) : base(options)
        {
        }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Cart { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.Role).HasDefaultValue("user");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
            
            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(e => e.Price).HasPrecision(10, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                entity.HasCheckConstraint("CK_Product_Price", "\"Price\" >= 0");
                entity.HasCheckConstraint("CK_Product_Stock", "\"Stock\" >= 0");
            });
            
            // Configure Cart entity
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasIndex(e => new { e.UserId, e.ProductId }).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                entity.HasCheckConstraint("CK_Cart_Quantity", "\"Quantity\" > 0");
                
                entity.HasOne(c => c.User)
                    .WithMany(u => u.CartItems)
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasOne(c => c.Product)
                    .WithMany(p => p.CartItems)
                    .HasForeignKey(c => c.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            // Configure Order entity
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(e => e.OrderTotal).HasPrecision(10, 2);
                entity.Property(e => e.Status).HasDefaultValue("Pending");
                entity.Property(e => e.Timestamp).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                entity.HasCheckConstraint("CK_Order_OrderTotal", "\"OrderTotal\" >= 0");
                entity.HasCheckConstraint("CK_Order_Status", "\"Status\" IN ('Pending', 'Processing', 'Shipped', 'Delivered', 'Cancelled')");
                
                entity.HasOne(o => o.User)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            // Configure OrderItem entity
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(e => e.Price).HasPrecision(10, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                entity.HasCheckConstraint("CK_OrderItem_Quantity", "\"Quantity\" > 0");
                entity.HasCheckConstraint("CK_OrderItem_Price", "\"Price\" >= 0");
                
                entity.HasOne(oi => oi.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasOne(oi => oi.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(oi => oi.ProductId)
                    .OnDelete(DeleteBehavior.Restrict); // Don't delete products if they have order items
            });
        }
    }
}