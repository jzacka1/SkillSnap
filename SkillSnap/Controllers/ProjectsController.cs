using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSnap.Server.Data;
using SkillSnap.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Memory;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SkillSnap.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly SkillSnapContext _context;
        private readonly IMemoryCache _cache;

        public ProjectsController(SkillSnapContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // GET: api/<ProjectsController>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProjects()
        {
            if(!_cache.TryGetValue("project-list", out List<Project> projects))
            {
                // optimized EF Core query: use AsNoTracking + AsSplitQuery to avoid cartesian explosion
                // and ConfigureAwait(false) for slightly better responsiveness in async contexts.
                projects = await _context.Projects
                    .AsNoTracking()
                    .Include(p => p.PortfolioUser)
                    .AsSplitQuery()
                    .ToListAsync()
                    .ConfigureAwait(false);
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5));
                _cache.Set("projects", projects, cacheEntryOptions);
            }
            return Ok(projects);
        }

        // GET api/<ProjectsController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }

        // POST api/<ProjectsController>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddProject([FromBody] Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            _cache.Remove("project-list"); // Invalidate cache after adding a new project
            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);
        }

        //// PUT api/<ProjectsController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<ProjectsController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
