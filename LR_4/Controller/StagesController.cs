using LR_4.Data;
using LR_4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LR_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StagesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public StagesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetByProject(int projectId)
        {
            var stages = await _db.ProjectStages
                .Where(s => s.ProjectId == projectId)
                .Include(s => s.AssignedUser)
                .ToListAsync();
            return Ok(stages);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var stage = await _db.ProjectStages
                .Include(s => s.AssignedUser)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (stage == null) return NotFound();
            return Ok(stage);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ProjectStage stage)
        {
            stage.Id = 0;
            _db.ProjectStages.Add(stage);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = stage.Id }, stage);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectStage updated)
        {
            var stage = await _db.ProjectStages.FindAsync(id);
            if (stage == null) return NotFound();

            stage.Name = updated.Name;
            stage.DateStart = updated.DateStart;
            stage.DateEnd = updated.DateEnd;
            stage.ActualEndDate = updated.ActualEndDate;
            stage.Status = updated.Status;
            stage.AssignedUserId = updated.AssignedUserId;

            await _db.SaveChangesAsync();
            return Ok(stage);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var stage = await _db.ProjectStages.FindAsync(id);
            if (stage == null) return NotFound();

            _db.ProjectStages.Remove(stage);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}