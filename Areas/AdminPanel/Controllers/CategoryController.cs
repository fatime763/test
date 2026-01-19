using Microsoft.AspNetCore.Mvc;
using VegetablesMVC.Areas.AdminPanel.CategoryVM;
using VegetablesMVC.Data;
using VegetablesMVC.Models;

namespace VegetablesMVC.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class CategoryController : Controller
    {
        private VegetablesDbContext _context { get; }
        public CategoryController(VegetablesDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Categories.Where(c=>!c.IsDeleted));
        }
        public IActionResult Create ()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryViewModel categoryView)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (_context.Categories.Any(c=>c.Name==categoryView.Name))
            {
                ModelState.AddModelError("Name","Name is Already Exsit");
                return View();
            }
            CategoryModel newCategory = new CategoryModel
            {
                Name= categoryView.Name
            };
            await _context.Categories.AddAsync(newCategory);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(int? id)
        {
            if (id==null)
            {
                return BadRequest();
            }
            CategoryModel existCategory = _context.Categories.Where(c => !c.IsDeleted).FirstOrDefault(c => c.Id == id);
            if (existCategory==null)
            {
                return NotFound();
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? id,CategoryModel category)
        {
            if (id == null)
            {
                return BadRequest();
            }
            CategoryModel existCategory = _context.Categories.Where(c => !c.IsDeleted).FirstOrDefault(c => c.Id == id);
         
            if (existCategory == null)
            {
                return NotFound();
            }
            existCategory.Name = category.Name;
            if (_context.Categories.Any(c => c.Name == category.Name))
            {
                ModelState.AddModelError("Name", "Name is Already Exsit");
                return View();
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            CategoryModel existCategory = _context.Categories.Where(c => !c.IsDeleted).FirstOrDefault(c => c.Id == id);
            if (existCategory == null)
            {
                return NotFound();
            }
            //_context.Remove(existCategory);
            existCategory.IsDeleted = true;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
