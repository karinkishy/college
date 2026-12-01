using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagement.Controllers;
public class ReadersController(LibraryDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Readers.OrderBy(r => r.FirstName).ToListAsync());
    public IActionResult Create() => View(new Reader());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Reader reader) { if (!ModelState.IsValid) return View(reader); db.Readers.Add(reader); await db.SaveChangesAsync(); TempData["Message"] = "Читатель зарегистрирован."; return RedirectToAction(nameof(Index)); }
}
