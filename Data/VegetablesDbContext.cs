using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VegetablesMVC.Models;

namespace VegetablesMVC.Data
{
    public class VegetablesDbContext : IdentityDbContext<AppUser>
 
    {
        public VegetablesDbContext(DbContextOptions options) : base(options)
        {
        }

       public DbSet<ProductModel> Products { get; set; }
         public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<ProductImgModel> ProductImages { get; set; }
    }
}
