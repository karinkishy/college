using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;
namespace LibraryManagement.Controllers;
public class HomeController(LibraryService library) : Controller { public async Task<IActionResult> Index() => View(await library.ShowStatistics()); }
