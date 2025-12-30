
using DAL.Controler.Views;
using Microsoft.AspNetCore.Mvc;

namespace API_DICAR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class V_PresentacionController : ControllerBase
    {
        [HttpPost("Lista")]
        [TokenDbFilter]
        public async Task<IActionResult> Lista()
        {
            var db= HttpContext.Items["DB"] as string;
            var resp = await V_Presentacion_controler.Lista(db);
            return Ok(resp);
        }
    }
}
