using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Common;
using RestoranMVC.Contexts;
using RestoranMVC.ViewModels.MealViewModels;

namespace RestoranMVC.Areas.Admin.Controllers
{
    public class MealController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environmet;
        private readonly string folderPath;

        public MealController(AppDbContext context, IWebHostEnvironment environmet)
        {
            _context = context;
            _environmet = environmet;
            folderPath=Path.Combine(_environmet.WebRootPath,"img");
        }

        public async Task<IActionResult> Index()
        {
            var meal = await _context.Meals.Select(x => new MealGetVM()
            {
                Id=x.Id,
                Name=x.Name,
                ImageUrl=x.ImageUrl,
                Description=x.Description,
                CategoryName=x.Category.Name
            }).ToListAsync();
            return View(meal);
        }


        public IActionResult C
    }
}
