using DAL.Controler.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_DICAR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RutaActualizacionEquipoController : ControllerBase
    {
        [HttpPost("Consultar/{NombreEquipo}")]
        [TokenDbFilter]
        public async Task<IActionResult> ConsultarActualizacionEquipo(string NombreEquipo)
        {
            try
            {
                var db = HttpContext.Items["DB"] as string;
                var resultado = await RutaActualizacionEquipo_controler.Consultar(db,NombreEquipo);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al consultar la actualización del equipo.", detalle = ex.Message });
            }
        }
    }
}
