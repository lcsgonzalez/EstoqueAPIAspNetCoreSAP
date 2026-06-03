using EstoqueAPIAspNetCoreSAP.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueAPIAspNetCoreSAP.Controller
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected IActionResult Resultado<T>(ResultadoPadrao<T> resultado)
        {
            return StatusCode(resultado.StatusCode, resultado);
        }
    }
}
