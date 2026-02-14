
using Microsoft.AspNetCore.Mvc;

namespace Skill2BizAgent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentController : ControllerBase
    {
        [HttpPost("generate")]
        public IActionResult Generate([FromBody] SkillRequest request)
        {
            var response = new
            {
                skill = request.Skill,
                services = new[]
                {
                    "Build MVP for startups",
                    "Create SaaS solutions",
                    "Consulting for tech companies"
                },
                pricing = new
                {
                    starter = 3000,
                    pro = 8000,
                    enterprise = 15000
                },
                income_estimate = new
                {
                    monthly_min = 15000,
                    monthly_max = 60000
                },
                market_score = 8.5
            };

            return Ok(response);
        }
    }

    public class SkillRequest
    {
        public string Skill { get; set; }
    }
}
