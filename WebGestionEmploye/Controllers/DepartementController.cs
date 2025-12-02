using Microsoft.AspNetCore.Mvc;
using Data;
using Models;
using Microsoft.EntityFrameworkCore;
using Services;

namespace WebGestionEmploye.Controllers;

public class DepartementController : Controller
{
    private readonly IDepartementService _departementService;

    public DepartementController(IDepartementService departementService)
    {
        _departementService = departementService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int pageNumber = 1)
    {
        const int pageSize = 5;
        var pagedResult = await _departementService.GetPagedAsync(pageNumber, pageSize);
        return View(pagedResult);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string Name)
    {
        if (!string.IsNullOrWhiteSpace(Name))
        {
            var departement = new Departement
            {
                Name = Name,
                DateCreation = DateTime.Now,
                IsActive = true
            };
            await _departementService.CreateAsync(departement);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var departement = await _departementService.GetByIdAsync(id);
        if (departement == null)
        {
            return NotFound();
        }
        return View(departement);
    }
}
