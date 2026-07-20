using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TAMGLWebAPI.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class JhedAutoNumController : ControllerBase
    {
         
        [HttpGet]
        [Route("API/WebAPI/GetJhedPOAutoNum")]
        public async Task<string> GetJhedPOAutoNum(string strVoucher, string strCnCode)
        { 
            return await new ClsAutoNum().JhedPOAutoNum(strVoucher, strCnCode);
        }
    }
}
