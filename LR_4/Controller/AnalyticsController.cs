using LR_4.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LR_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly AnalyticsService _analytics;

        public AnalyticsController(AnalyticsService analytics)
        {
            _analytics = analytics;
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> AnalyzeProject(int projectId)
        {
            var result = await _analytics.AnalyzeProject(projectId);
            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> AnalyzeAll()
        {
            var results = await _analytics.AnalyzeAll();
            return Ok(results);
        }
    }
}