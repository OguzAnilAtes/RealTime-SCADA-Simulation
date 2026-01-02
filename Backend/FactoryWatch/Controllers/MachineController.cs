using FactoryWatch.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryWatch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MachineController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MachineController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/machine/latest
        [HttpGet("latest")]
        public async Task<IActionResult> GetLatestMetrics()
        {
            // Mantık: Her Makine ismine göre grupla, grubun içindeki en güncel tarihi al.

            var latestLogs = await _context.MachineLogs
                .GroupBy(m => m.MachineName)
                .Select(g => g.OrderByDescending(x => x.CreatedAt).FirstOrDefault())
                .ToListAsync();

            return Ok(latestLogs);
        }
    }
}