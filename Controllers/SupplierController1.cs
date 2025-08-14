using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Core.Models;

namespace MVC_Core.Controllers
{
    public class SupplierController1 : Controller
    {
        private readonly ApplicationDbContext _context;
        public SupplierController1(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var suppliers = await _context.Suppliers.Include(s => s.SupplyAddresses).ToListAsync();
            return View(suppliers);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Supplier supplier, IFormFile? logo)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (logo != null && logo.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Logos");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Path.GetFileNameWithoutExtension(logo.FileName);
                    var extension = Path.GetExtension(logo.FileName);
                    var uniqueFileName = $"{fileName}_{Guid.NewGuid().ToString()}{extension}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await logo.CopyToAsync(stream);
                    supplier.Logo = uniqueFileName;
                }

                if (supplier.SupplierId > 0)
                {
                    // Edit
                }
                else
                {
                    // Add new supplier
                    _context.Suppliers.Add(supplier);
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine("Error Occurred: " + ex.Message);
                return BadRequest();
            }
        }
    }
}
