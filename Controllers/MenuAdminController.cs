using Microsoft.AspNetCore.Mvc;
using CafeteriaMVC.Data;

namespace CafeteriaMVC.Controllers;

public class MenuAdminController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var productos = ProductoRepository.ObtenerTodos();
        return View(productos);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        ProductoRepository.CambiarEstado(id);
        return RedirectToAction(nameof(Index));
        
    }

}