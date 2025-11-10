using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Models;

namespace RestaurantManagement.Context
{
    public class RestaurantContext: IdentityDbContext<AppUser>
    {
        public DbSet<Catogry>catogries { get; set; }
        public DbSet<MenuItem> Items { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderItem> orderItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<DailyItemStats> DailyItemStats { get; set; }



        public RestaurantContext(DbContextOptions<RestaurantContext> options) : base(options)
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer(" Data Source=DESKTOP-5N1BNQ8 ; Initial Catalog = MyRestaurant; Integrated Security = true; Encrypt = false");
        //    }
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderItem>()
    .HasOne(oi => oi.Order)
    .WithMany(o => o.OrderItems)
    .HasForeignKey(oi => oi.OrderId)
    .OnDelete(DeleteBehavior.Cascade);




            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>()
    .HasOne(o => o.Customer)
    .WithMany() 
    .HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<MenuItem>()
                .HasOne(m => m.Catogry)
                .WithMany(c => c.MenuItems)
                .HasForeignKey(m => m.CatogryId);

          

        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach( var  entry in ChangeTracker.Entries<BaseEntity>())
            {
                if(entry.State== EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = null;
                }
                else if(entry.State== EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }

            }
            return await base.SaveChangesAsync(cancellationToken);


        }

    }
}
