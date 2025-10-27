using BlazorPanier.Models;
using BlazorPanier.Data;
using Microsoft.EntityFrameworkCore;
namespace BlazorPanier.Services
{
    public class ProduitService
    {
        private readonly BlazorPanierContext _context;

        public ProduitService(BlazorPanierContext context)
        {
            _context = context;
        }
        // Récupère tous les produits de la base
        public async Task<List<Produit>> GetProduitsAsync()
        {
            return await _context.Produits.ToListAsync();
        }
        // Ajoute un nouveau produit
        public async Task AjouterProduitAsync(Produit produit)
        {
            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();
        }
        // Supprime un produit par son ID
        public async Task SupprimerProduitAsync(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit != null)
            {
                _context.Produits.Remove(produit);
                await _context.SaveChangesAsync();
            }
        }

        // Modifie un produit existant
        public async Task ModifierProduitAsync(Produit produit)
        {
            // Récupère le produit à modifier
            var existing = await _context.Produits.FindAsync(produit.Id);
            if (existing == null)
                throw new Exception("Produit non trouvé");

            // Mettre à jour les champs
            existing.Nom = produit.Nom;
            existing.Description = produit.Description;
            existing.Prix = produit.Prix;
            existing.Quantite = produit.Quantite;

            // Sauvegarder les changements
            await _context.SaveChangesAsync();
        }

        // Récupère un produit par son ID
        public async Task<Produit?> GetProduitByIdAsync(int id)
        {
            return await _context.Produits.FindAsync(id);
        }
    }
}

