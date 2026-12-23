using Microsoft.AspNetCore.Mvc;
using CafeteriaMVC.Data;

namespace CafeteriaMVC.Controllers;

public class MenuController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var productosActivos=ProductoRepository.ObtenerActivos();
        return View(productosActivos);
        
    }
}