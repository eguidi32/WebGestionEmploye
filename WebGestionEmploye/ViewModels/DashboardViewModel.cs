using Models;

namespace WebGestionEmploye.ViewModels
{
    public class DashboardViewModel
    {
        // Statistiques
        public int TotalDepartements { get; set; }
        public int ActiveDepartements { get; set; }
        public int TotalEmployes { get; set; }
        public int ActiveEmployes { get; set; }
        
        // Données paginées
        public PagedResult<Departement> Departements { get; set; } = new();
        public PagedResult<Employe> Employes { get; set; } = new();
    }
}
