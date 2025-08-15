using ASP.NET_6_CORE_WEB_API_REST.Models;
using ASP.NET_6_CORE_WEB_API_REST.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
namespace ASP.NET_6_CORE_WEB_API_REST.Properties.Controllers
{
    public class HomeController : Controller
    {
        private readonly IServicio_API _servicio_api;

        public HomeController(IServicio_API servicio_API)
        {
            _servicio_api = servicio_API; // se reultiliza la clase del servicio, donde tiene todos los metodos para ejecutar las API´S
        }

        public async Task<ActionResult> Index()
        {
            List<Producto> Lista = await _servicio_api.Lista(); // puede acceder a el servicio del api que enlista los prodcutos
            return View(Lista);
        }

        public async Task<ActionResult> Producto(int Id)
        {
            Producto modelo_Producto = new Producto(); // Declaracion de un nuevo modelo    
            ViewBag.Action = "Nuevo Producto";

            if (Id != 0) // si es diferente entonces obtiene el producto por Id
            {
                modelo_Producto = await _servicio_api.Obtener(Id);
                ViewBag.Action = "Editar Producto";
            }

            return View(modelo_Producto);
        }
        // Guardar cualquier cambio que se haya realizado
        [HttpPost]
        public async Task<IActionResult> GuardarCambios(Producto ob_Producto)
        {
            bool respuesta;

            if (ob_Producto.Id == 0) // si se cumple la condicion es un nuevo producto y se debe de guardar y sino editar
            {
                respuesta = await _servicio_api.Guardar(ob_Producto);
            }
            else
            {
                respuesta = await _servicio_api.Editar(ob_Producto);
            }

            if (respuesta) // si es exitosa la respuesta entonces rediriga hacia Index
                return RedirectToAction("Index");
            else
                return NoContent();
        }
        // Metodo para eliminar un producto por Id
        [HttpGet]
        public async Task<IActionResult> Eliminar(int Id)
        {
            var respuesta = await _servicio_api.Eliminar(Id); // espera al servicio eliminar del api 

            if (respuesta) // si es exitosa la respuesta entonces rediriga hacia Index
                return RedirectToAction("Index");
            else
                return NoContent();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
