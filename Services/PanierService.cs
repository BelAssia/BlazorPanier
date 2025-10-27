using Microsoft.JSInterop;
using BlazorPanier.Models;
using System.Text.Json;

namespace BlazorPanier.Services
{
    public class PanierService
    {
        private readonly IJSRuntime _js;
        // Clé pour le localStorage
        private const string KEY = "panier";

        public PanierService(IJSRuntime js)
        {
            _js = js;
        }
        // Récupère le panier depuis le localStorage
        public async Task<List<PanierItem>> GetPanierAsync()
        {
            var json = await _js.InvokeAsync<string>("localStorage.getItem", KEY);
            if (string.IsNullOrEmpty(json)) return new List<PanierItem>();
            return JsonSerializer.Deserialize<List<PanierItem>>(json)!;
        }
        // Sauvegarde le panier dans le localStorage
        public async Task SavePanierAsync(List<PanierItem> panier)
        {
            var json = JsonSerializer.Serialize(panier);
            await _js.InvokeVoidAsync("localStorage.setItem", KEY, json);
        }

        // Ajoute un produit au panier avec vérification du stock
        public async Task<bool> AjouterProduitAsync(BlazorPanier.Models.Produit produit, int quantite)
        {
            // Vérifie que la quantité est positive
            if (quantite <= 0) return false;

            var panier = await GetPanierAsync();
            var item = panier.FirstOrDefault(p => p.ProduitId == produit.Id);
            // Calcule la quantité totale après ajout
            int quantiteTotale = item?.Quantite + quantite ?? quantite;

            // Vérifie si le stock est suffisant
            if (quantiteTotale > produit.Quantite)
                return false; // Stock insuffisant

            // Met à jour la quantité ou ajoute un nouvel item
            if (item != null)
                item.Quantite += quantite;
            else
                panier.Add(new PanierItem
                {
                    ProduitId = produit.Id,
                    Nom = produit.Nom,
                    Prix = produit.Prix,
                    Quantite = quantite
                });

            await SavePanierAsync(panier);
            return true;
        }

        // Supprime un produit du panier
        public async Task SupprimerProduitAsync(int produitId)
        {
            var panier = await GetPanierAsync();
            panier.RemoveAll(p => p.ProduitId == produitId);
            await SavePanierAsync(panier);
        }

        // Vide complètement le panier
        public async Task ViderPanierAsync()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", KEY);
        }

        // Modifie la quantité d'un produit dans le panier
        public async Task<bool> ModifierQuantiteAsync(int produitId, int quantite, int stockDisponible)
        {
            // Si quantité <= 0, supprime le produit
            if (quantite <= 0)
            {
                await SupprimerProduitAsync(produitId);
                return true;
            }

            // Vérifie si le stock est suffisant
            if (quantite > stockDisponible)
                return false; // Stock insuffisant

            // Met à jour la quantité
            var panier = await GetPanierAsync();
            var item = panier.FirstOrDefault(p => p.ProduitId == produitId);
            if (item != null)
            {
                item.Quantite = quantite;
            }
            await SavePanierAsync(panier);
            return true;
        }

    }
}
