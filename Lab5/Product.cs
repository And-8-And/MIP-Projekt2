using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    public class Product
    {
        [Key] public int Id { get; set; }
        [MaxLength(30)] public string Name { get; set; }
        [MaxLength(500)] public string Description { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public int Quantity { get ; set; }

        public int CategoryId { get; set; }
        public virtual ProductCategories Category { get; set; }
    }

    public class ProductCategories
    {
        [Key]public int Id { get; set; }
        [MaxLength(50)]public string Name { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }

    public class SalesHistory
    {
        [Key]public int Id { get; set; }
        public int ProductId { get; set; }
        public int QuantitySold { get; set; }
        public DateTime SaleDate { get; set; }

        public virtual Product Product { get; set; }
    }

    public class ProductDbContext : DbContext
    {
        public ProductDbContext() : base("name=ProductDbContext")
        {
            Database.SetInitializer(new DropCreateDatabaseAlways<ProductDbContext>());
        }

        public DbSet<Product> Product { get; set; }
        public DbSet<ProductCategories> ProductCategories { get; set; }
        public DbSet<SalesHistory> SalesHistory { get; set; }
    }

}
