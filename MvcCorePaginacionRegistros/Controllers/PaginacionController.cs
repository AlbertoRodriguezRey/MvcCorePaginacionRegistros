using Microsoft.AspNetCore.Mvc;

namespace MvcCorePaginacionRegistros.Controllers
{
    public class PaginacionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult>
    GrupoVistaDepartamentos(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            int numRegistros =
                await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();
            ViewData["REGISTROS"] = numRegistros;
            List<VistaDe> departamentos =
                await this.repo.GetGrupoVistaDepartamentoAsync
                (posicion.Value);
            return View(departamentos);
        }
    }
}
