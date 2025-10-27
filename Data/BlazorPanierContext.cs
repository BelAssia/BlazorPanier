using BlazorPanier.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorPanier.Data
{
    public class BlazorPanierContext : DbContext
    {
        public BlazorPanierContext(DbContextOptions<BlazorPanierContext> options)
            : base(options)
        {
        }
        
        public DbSet<Produit> Produits { get; set; }
    }

}





