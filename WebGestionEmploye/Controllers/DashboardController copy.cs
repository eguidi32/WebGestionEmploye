using Microsoft.AspNetCore.Mvc;
using Services;
using WebGestionEmploye.ViewModels;

namespace WebGestionEmploye.Controllers;

public class DashboardController : Controller
{
    private readonly IDepartementService _departementService;
    private readonly IEmployeService _employeService;

    public DashboardController(IDepartementService departementService, IEmployeService employeService)
    {
        _departementService = departementService;
        _employeService = employeService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int deptPage = 1, int empPage = 1)
    {
        const int pageSize = 5;

        var viewModel = new DashboardViewModel
        {
            // Statistiques
            TotalDepartements = await _departementService.GetTotalCountAsync(),
            ActiveDepartements = await _departementService.GetActiveCountAsync(),
            TotalEmployes = await _employeService.GetTotalCountAsync(),
            ActiveEmployes = await _employeService.GetActiveCountAsync(),
            
            // Données paginées
            Departements = await _departementService.GetPagedAsync(deptPage, pageSize),
            Employes = await _employeService.GetPagedEmployesAsync(empPage, pageSize, null, null, null)
        };

        return View(viewModel);
    }
}
