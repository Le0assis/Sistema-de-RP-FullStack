using ErpAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace ErpAPI.Data.Context
{
    public class DataContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }

        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }

        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>()
                .HasKey(client => client.Id);

            modelBuilder.Entity<Product>()
                .HasKey(product => product.Id);

            modelBuilder.Entity<Sale>()
                .HasKey(sale => sale.Id)
                .HasOne(sale => sale.Product)
                .WithMany(prod => prod.Sales)
                .HasForeing(sale => sale.ProductId)
                .HasOne(sale => sale.Client)
                .WithMany(client => client.Sales)
                .HasForeing(sale => sale.ClientId);

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
