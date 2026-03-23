using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DotNetTask.Server.Data;

namespace DotNetTask.Server.Controllers
{
    
    [Authorize] // Meken thamai Access Token eka balanne [cite: 13]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context) { _context = context; }

        [HttpGet("data")]
        public IActionResult GetData()
        {
            var data = _context.DashboardData.ToList();
            return Ok(data);
        }
    }
}