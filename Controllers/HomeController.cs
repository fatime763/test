using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VegetablesMVC.Data;
using VegetablesMVC.HomeVM;
using VegetablesMVC.Models;
namespace VegetablesMVC.Controllers
{
    public class HomeController : Controller
    {
     private VegetablesDbContext _context { get; }
        public HomeController(VegetablesDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<ProductModel> products =_context.Products.Where(p=>!p.IsDeleted).Include(c=>c.Category)
                .Include(pi=>pi.ProductImages).ToList();
            List<CategoryModel> categories = _context.Categories.Where(c=>!c.IsDeleted).ToList();
            HomeViewModels homeVM = new HomeViewModels()
            {
                Products = products,
                Categories = categories
            };
            return View(homeVM);
        }

   
    }
}
