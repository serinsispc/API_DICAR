using DAL.Controler.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_DICAR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicenciaController : ControllerBase
    {
        [HttpPost("ValidarLicencia/{clave}")]
        [TokenDbFilter]
        public async Task<IActionResult> ValidarLicencia(string clave)
        {
            // Lógica para validar la licencia
            var db= HttpContext.Items["DB"] as string;
            var esValida = await Licencia_controler.Consultar(db,clave);
            return Ok(esValida);
        }
    }
}
