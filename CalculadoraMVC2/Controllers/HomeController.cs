using System.Diagnostics;
using CalculadoraMVC2.Models;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraMVC2.Controllers
{



    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new CalculadoraModel());
        }

        [HttpPost]
        public IActionResult Index(CalculadoraModel model)
        {
            if (model.Operacion == "sumar")
                model.Resultado = model.Numero1 + model.Numero2;
            else if (model.Operacion == "restar")
                model.Resultado = model.Numero1 - model.Numero2;

            return View(model);
        }
    }
}
