using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models;
using Services;

namespace WebGestionEmploye.Controllers;

public class EmployeController : Controller
{
    private readonly IEmployeService _employeService;
    private readonly IDepartementService _departementService;

    public EmployeController(IEmployeService employeService, IDepartementService departementService)
    {
        _employeService = employeService;
        _departementService = departementService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? numero, int? departementId, bool? isActive, int pageNumber = 1)
    {
        const int pageSize = 10;
        
        var pagedResult = await _employeService.GetPagedEmployesAsync(pageNumber, pageSize, numero, departementId, isActive);

        var departements = await _departementService.GetAllAsync();
        ViewBag.Departements = new SelectList(departements, "Id", "Name");
        ViewBag.SearchNumero = numero;
        ViewBag.SearchDepartementId = departementId;
        ViewBag.SearchIsActive = isActive;
        ViewBag.PageNumber = pageNumber;

        return View(pagedResult);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var departements = await _departementService.GetAllAsync();
        ViewBag.Departements = new SelectList(departements, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employe employe, IFormFile? photoFile)
    {
        if (ModelState.IsValid)
        {
            // Gérer l'upload de la photo
            if (photoFile != null && photoFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(photoFile.FileName).ToLowerInvariant();
                
                if (allowedExtensions.Contains(extension))
                {
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "photos");
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photoFile.CopyToAsync(stream);
                    }
                    
                    employe.PhotoUrl = $"/uploads/photos/{fileName}";
                }
            }
            
            await _employeService.CreateEmployeAsync(employe);
            return RedirectToAction(nameof(Index));
        }

        var departements = await _departementService.GetAllAsync();
        ViewBag.Departements = new SelectList(departements, "Id", "Name");
        return View(employe);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var employe = await _employeService.GetEmployeByIdAsync(id);
        if (employe == null)
        {
            return NotFound();
        }

        var departements = await _departementService.GetAllAsync();
        ViewBag.Departements = new SelectList(departements, "Id", "Name", employe.DepartementId);
        return View(employe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Employe employe, IFormFile? photoFile)
    {
        if (id != employe.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            // Gérer l'upload de la nouvelle photo
            if (photoFile != null && photoFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(photoFile.FileName).ToLowerInvariant();
                
                if (allowedExtensions.Contains(extension))
                {
                    // Supprimer l'ancienne photo si elle existe
                    if (!string.IsNullOrEmpty(employe.PhotoUrl))
                    {
                        var oldPhotoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", employe.PhotoUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldPhotoPath))
                        {
                            System.IO.File.Delete(oldPhotoPath);
                        }
                    }
                    
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "photos");
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photoFile.CopyToAsync(stream);
                    }
                    
                    employe.PhotoUrl = $"/uploads/photos/{fileName}";
                }
            }
            
            await _employeService.UpdateEmployeAsync(employe);
            return RedirectToAction(nameof(Index));
        }

        var departements = await _departementService.GetAllAsync();
        ViewBag.Departements = new SelectList(departements, "Id", "Name", employe.DepartementId);
        return View(employe);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var employe = await _employeService.GetEmployeByIdAsync(id);
        if (employe == null)
        {
            return NotFound();
        }
        return View(employe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(int id)
    {
        var result = await _employeService.ArchiveEmployeAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _employeService.DeleteEmployeAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }
}
