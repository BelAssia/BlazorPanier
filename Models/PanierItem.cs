namespace BlazorPanier.Models
{
    public class PanierItem
    {
        public int ProduitId { get; set; }
        public string Nom { get; set; } = "";
        public decimal Prix { get; set; }
        public int Quantite { get; set; }
        // Propriété calculée
        public decimal Total => Prix * Quantite;

    }
}
