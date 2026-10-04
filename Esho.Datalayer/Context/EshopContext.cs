using Eshop.Datalayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Eshop.Datalayer.Context
{
    public class EshopContext:DbContext
    {
        public EshopContext(DbContextOptions<EshopContext> options)
            : base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ProductGroup> ProductGroups { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<ProductGallery> ProductGalleries { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderDetail> orderDetails { get; set; }

    }
}
