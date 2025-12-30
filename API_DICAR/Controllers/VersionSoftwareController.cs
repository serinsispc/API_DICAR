using DAL.Controler.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_DICAR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VersionSoftwareController : ControllerBase
    {
        [HttpPost("UltimaVersion")]
        [TokenDbFilter]
        public async Task<IActionResult> UltimaVersion()
        {
            try
            {
                var db = HttpContext.Items["DB"] as string; // la DB viene del filtro
                var ultima = await VersionSoftware_controler.UltimaVersion(db);
                return Ok(ultima); // devuelve un int en JSON
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error al consultar la última versión del software.",
                        detalle = ex.Message
                    });
            }
        }

        // 🔹 CONSULTAR POR ID DE VERSIÓN
        [HttpPost("Consultar/{VersionActual}")]
        [TokenDbFilter]
        public async Task<IActionResult> ConsultarVersionSoftware(int VersionActual)
        {
            try
            {
                var db = HttpContext.Items["DB"] as string; // viene del TokenDbFilter
                var resultado = await VersionSoftware_controler.Consultar(db, VersionActual);
                return Ok(resultado); // devuelve un objeto VersionSoftware (o null / vacío)
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error al consultar la versión del software.",
                        detalle = ex.Message
                    });
            }
        }
    }
}
