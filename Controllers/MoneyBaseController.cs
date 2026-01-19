using Microsoft.AspNetCore.Mvc;
using MoneyBaseTest.Services;


namespace MoneyBaseTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoneyBaseController : ControllerBase
    {
        private readonly ChatCoordinatorService _coordinator;

        public MoneyBaseController(ChatCoordinatorService coordinator) => _coordinator = coordinator;

        [HttpPost("create")]
        public IActionResult CreateSession()
        {
            var result = _coordinator.RequestChat();
            return result.Success ? Ok(new { result.SessionId }) : StatusCode(503, "NOK");  
        }

        [HttpGet("poll/{sessionId}")]
        public IActionResult Poll(string sessionId)
        {
            _coordinator.UpdatePoll(sessionId); 
            return Ok("OK");
        }
    }
}
