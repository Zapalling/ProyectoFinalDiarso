using Microsoft.AspNetCore.Mvc;
using ShalomLogistica.Logica;

namespace ProyectoFinalDIARSO.Controllers
{
    public class EncomiendasController : Controller
    {
        private EnvioFacade _envioFacade = new EnvioFacade();

        // GET: Muestra el formulario
        public IActionResult Index()
        {
            return View();
        }

        // POST: Procesa el formulario
        [HttpPost]
        public IActionResult Registrar(string remitente, string destino, decimal peso, bool seguro, bool fragil)
        {
            try
            {
                _envioFacade.ProcesarEnvio(remitente, destino, peso, seguro, fragil);
                ViewBag.Mensaje = "¡Éxito! El paquete ha sido registrado y cobrado.";
                return View("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ocurrió un error: " + ex.Message;
                return View("Index");
            }
        }
    }
}
