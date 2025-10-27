using System.ComponentModel;
using System.Runtime.CompilerServices;
using BlazorPanier.Models;
using BlazorPanier.Services;

namespace BlazorPanier.ViewModels
{
    public class PanierViewModel : INotifyPropertyChanged
    {
        private readonly PanierService _panierService;
        private readonly ProduitService _produitService;

        public PanierViewModel(PanierService panierService, ProduitService produitService)
        {
            _panierService = panierService;
            _produitService = produitService;
        }

        private List<PanierItem> _panier = new();
        public List<PanierItem> Panier
        {
            get => _panier;
            set { _panier = value; OnPropertyChanged(); }
        }

        // Charge le panier depuis le localStorage
        public async Task ChargerPanierAsync()
        {
            Panier = await _panierService.GetPanierAsync();
        }

        // Ajoute un produit au panier avec vérification du stock
        public async Task<bool> AjouterProduitAsync(Produit produit, int quantite)
        {
            // Validation initiale
            if (quantite <= 0) return false;
            if (produit.Quantite <= 0) return false; // Produit en rupture

            // Appel au service pour l'ajout
            bool ajoutReussi = await _panierService.AjouterProduitAsync(produit, quantite);

            if (ajoutReussi)
            {
                await ChargerPanierAsync();
                return true;
            }
            return false; // Échec - stock insuffisant
        }

        // Supprime un produit du panier
        public async Task SupprimerProduitAsync(int produitId)
        {
            await _panierService.SupprimerProduitAsync(produitId);
            await ChargerPanierAsync();
        }



        // Modifie la quantité d'un produit dans le panier
        public async Task<bool> ModifierQuantiteAsync(int produitId, int quantite)
        {
            // Récupérer le produit pour vérifier le stock
            var produit = await _produitService.GetProduitByIdAsync(produitId);
            if (produit == null) return false;

            bool modificationReussie = await _panierService.ModifierQuantiteAsync(
                produitId, quantite, produit.Quantite);

            if (modificationReussie)
            {
                await ChargerPanierAsync();
                return true;
            }
            return false; // Échec - stock insuffisant
        }

        // Vide complètement le panier
        public async Task ViderPanierAsync()
        {
            await _panierService.ViderPanierAsync();
            Panier.Clear();
            OnPropertyChanged(nameof(Panier));
        }




        // Valide la commande et décrémente les stocks
        public async Task<(bool Success, string Message)> ValiderCommandeAsync()
        {
            var erreurs = new List<string>();
    
            // Vérifier tous les produits avant toute modification
            foreach (var item in Panier)
            {
                var produit = await _produitService.GetProduitByIdAsync(item.ProduitId);
                if (produit == null)
                {
                    erreurs.Add($"{item.Nom} : Produit non trouvé");
                }
                else if (item.Quantite > produit.Quantite)
                {
                    erreurs.Add($"{item.Nom} : Stock insuffisant (demandé: {item.Quantite}, disponible: {produit.Quantite})");
                }
            }

            if (erreurs.Any())
                return (false, string.Join("; ", erreurs));

            // Décrémente les stocks
            try
            {
                foreach (var item in Panier)
                {
                    var produit = await _produitService.GetProduitByIdAsync(item.ProduitId);
                    if (produit != null)
                    {
                        produit.Quantite -= item.Quantite;
                        await _produitService.ModifierProduitAsync(produit);
                    }
                }

                await ViderPanierAsync();
                return (true, "Commande validée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de la validation : {ex.Message}");
            }
        }

        // Vérifie si un produit est disponible en quantité demandée
        public async Task<bool> VerifierDisponibiliteAsync(int produitId, int quantiteDemandee)
        {
            var produit = await _produitService.GetProduitByIdAsync(produitId);
            return produit != null && quantiteDemandee <= produit.Quantite;
        }
        // Récupère un produit par son ID
        public async Task<Produit?> GetProduitAsync(int produitId)
        {
            return await _produitService.GetProduitByIdAsync(produitId);
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
