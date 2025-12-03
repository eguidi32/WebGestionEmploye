using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class Departement
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Le nom du département est obligatoire.")]
        [StringLength(100, ErrorMessage = "Le nom du département ne peut pas dépasser 100 caractères.")]
        public required string Name { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = false;
        
        // Propriété de navigation pour les employés
        public ICollection<Employe>? Employes { get; set; }
        
        // Propriété calculée pour le nombre d'employés
        [NotMapped]
        public int NombreEmployes => Employes?.Count ?? 0;
    }
}