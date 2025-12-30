using DAL.Controler.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_DICAR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReporteActualizacionEquipoController : ControllerBase
    {
        [HttpPost("Consultar/{NombreEquipo}/{NombreVersion}")]
        [TokenDbFilter]
        public async Task<IActionResult> ConsultarX_NombreEquipo_NOmbreActualizacion(
            string NombreEquipo,
            string NombreVersion)
        {
            try
            {
                var db = HttpContext.Items["DB"] as string;
                var resultado = await ReporteActualizacionEquipo_controler.Consultar(
                    db,
                    NombreEquipo,
                    NombreVersion
                );

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error al consultar el reporte de actualización del equipo.",
                        detalle = ex.Message
                    });
            }
        }
    }
}
