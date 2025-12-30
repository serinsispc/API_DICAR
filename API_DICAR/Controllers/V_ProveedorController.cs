
using DAL.Controler.Views;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_DICAR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class V_ProveedorController : ControllerBase
    {
        [HttpPost("GetProveedores")]
        [TokenDbFilter]
        public async Task<IActionResult> GetProveedores()
        {
            try
            {
                var db = HttpContext.Items["DB"] as string;
                var result = await V_Proveedor_controler.Lista(db);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
    }
}
