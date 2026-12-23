using Microsoft.AspNetCore.Mvc;
using Services;
using Zxcvbn;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StrongPasswordController : ControllerBase
    {
        IStrongPasswordService _strongPasswordService;
        public StrongPasswordController(IStrongPasswordService strongPasswordService)
        {
            _strongPasswordService = strongPasswordService;
        }
        // POST api/<ValuesController>
        //The assignment asks controller actions to use DTOs (for example ResultDto), not the plain model Result
        [HttpPost]
        public ActionResult<Result> Post([FromBody] string password)
        {
            return Ok(_strongPasswordService.GetStrongPassword(password));
        }
    }
}
