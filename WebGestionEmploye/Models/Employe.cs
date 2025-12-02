using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Employe
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Le numéro est obligatoire.")]
        [StringLength(50)]
        public required string Numero { get; set; }
        
        [Required(ErrorMessage = "Le nom et prénom sont obligatoires.")]
        [StringLength(200)]
        public required string NomPrenom { get; set; }
        
        [StringLength(20)]
        public string? Telephone { get; set; }
        
        public DateTime DateEmbauche { get; set; } = DateTime.Now;
        
        public int DepartementId { get; set; }
        
        public Departement? Departement { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public string? PhotoUrl { get; set; }
    }
}
