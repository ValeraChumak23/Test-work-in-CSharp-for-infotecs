using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimescaleApi.Data;

namespace TimescaleApi.Controllers
{
    public class Last_ten_valuesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<Last_ten_valuesController> _logger;
        public Last_ten_valuesController(AppDbContext context, ILogger<Last_ten_valuesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("Get_last_10_values_filter_from_filename")]
        public async Task<IActionResult> Get_value(string Full_filename)
        {
            var list = await _context.Results.Where(x => x.FileName.Contains(Full_filename)).ToListAsync();
            var new_list = list.TakeLast(10).OrderBy(x => x.StartDate).ToList();
            return Ok(new_list);
        }


    }
}
