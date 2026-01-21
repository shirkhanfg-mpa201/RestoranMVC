using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestoranMVC.Contexts;
using RestoranMVC.Models;
using RestoranMVC.ViewModels.CategoryViewModels;

namespace RestoranMVC.Areas.Admin.Controllers;
[Area("Admin")]

public class CategoryController(AppDbContext _context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var category = await _context.Categories.Select(x => new CategoryGetVM
        {
            Id=x.Id,
            Name=x.Name
        }).ToListAsync();
        return View(category);
    }

    [HttpGet]
    public IActionResult Create() {

        return View();
    
    }

    [HttpPost]

    public async Task<IActionResult> Create(CategoryCreateVM vm) {
        if (!ModelState.IsValid) return View(vm);
        Category category = new()
        {

            Name=vm.Name
        };


        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id) {
        var deletedCategory = await _context.Categories.FindAsync(id);

        if (deletedCategory is null) { return NotFound(); }

        _context.Categories.Remove(deletedCategory);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    
    }

    [HttpGet]

    public async Task<IActionResult> Update(int id) {
        var category = await _context.Categories.FindAsync(id);

        if (category is null) return NotFound();

        CategoryUpdateVM vm = new()
        {
            Id=category.Id,
            Name=category.Name

        };

        return View(vm);
    
    }


    [HttpPost]

    public async Task<IActionResult> Update(CategoryUpdateVM vm) {
        if (!ModelState.IsValid) return View(vm);
        var updatedCategory = await _context.Categories.FirstOrDefaultAsync(x=>x.Id==vm.Id);

        if (updatedCategory is null) return NotFound();

        updatedCategory.Name = vm.Name;

        _context.Categories.Update(updatedCategory);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    
    }
}
