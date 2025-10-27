using System.ComponentModel;
using System.Runtime.CompilerServices;
using BlazorPanier.Models;
using BlazorPanier.Services;

namespace BlazorPanier.ViewModels
{
    public class ProduitViewModel : INotifyPropertyChanged
    {
        private readonly ProduitService _service;

        public ProduitViewModel(ProduitService service)
        {
            _service = service;
            NouveauProduit = new Produit();
        }

        private List<Produit> _produits = new();
        public List<Produit> Produits
        {
            get => _produits;
            set { _produits = value; OnPropertyChanged(); }
        }
        // Produit en cours de création
        public Produit NouveauProduit { get; set; }

        // Charge la liste des produits depuis la base
        public async Task ChargerProduitsAsync()
        {
            Produits = await _service.GetProduitsAsync();
            OnPropertyChanged(nameof(Produits));
        }
        // Ajoute un nouveau produit
        public async Task AjouterProduitAsync()
        {
            await _service.AjouterProduitAsync(NouveauProduit);
            await ChargerProduitsAsync();
            // Réinitialise le formulaire
            NouveauProduit = new Produit();
            OnPropertyChanged(nameof(NouveauProduit));
        }

        // Supprime un produit par son ID
        public async Task SupprimerProduitAsync(int id)
        {
            await _service.SupprimerProduitAsync(id);
            await ChargerProduitsAsync();
        }
        // Modifie un produit existant
        public async Task ModifierProduitAsync(Produit produit)
        {
            await _service.ModifierProduitAsync(produit);
            await ChargerProduitsAsync();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
