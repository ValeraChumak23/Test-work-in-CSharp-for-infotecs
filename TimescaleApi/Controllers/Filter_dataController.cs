using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimescaleApi.Data;

namespace TimescaleApi.Controllers
{
    public class Filter_dataController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<Filter_dataController> _logger;
        public Filter_dataController(AppDbContext context, ILogger<Filter_dataController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("Sort_by_filename")]
        public async Task<IActionResult> Get_from_filename(string name)
        {
            var list = await _context.Results.Where(x => x.FileName.Contains(name)).ToListAsync();
            return Ok(list);
        }

        [HttpGet("Sort_by_StartDate")]
        public async Task<IActionResult> Get_from_date(DateTime startdate, DateTime enddate,string Format_write_data = "YYYY-mm-dd (Example data:2025-03-03)")
        {
            var utcStart = DateTime.SpecifyKind(startdate, DateTimeKind.Utc);
            var utcEnd = DateTime.SpecifyKind(enddate, DateTimeKind.Utc);
            var list = await _context.Results.Where(x => x.StartDate.Date >= utcStart.Date && x.StartDate.Date <= utcEnd.Date).ToListAsync();
            return Ok(list);
        }

        [HttpGet("Sort_by_avg-Value")]
        public async Task<IActionResult> Get_from_avgvalue(double startValue, double endValue)
        {
            var list = await _context.Results.Where(x => x.AvgValue >= startValue && x.AvgValue <= endValue).ToListAsync();
            return Ok(list);
        }

        [HttpGet("Sort_by_avg-ExecutionTime")]
        public async Task<IActionResult> Get_from_avexecutionTime(double startValue, double endValue)
        {
            var list = await _context.Results.Where(x => x.AvgExecutionTime >= startValue && x.AvgExecutionTime <= endValue).ToListAsync();
            return Ok(list);
        }
    }
}
