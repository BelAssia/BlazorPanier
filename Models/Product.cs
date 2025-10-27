using System.ComponentModel.DataAnnotations;

namespace BlazorPanier.Models
{
    public class Produit
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La description ne peut pas dépasser 500 caractères")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prix est requis")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "La quantité est requise")]
        [Range(0, int.MaxValue, ErrorMessage = "La quantité ne peut pas être négative")]
        public int Quantite { get; set; }

        
    }
}