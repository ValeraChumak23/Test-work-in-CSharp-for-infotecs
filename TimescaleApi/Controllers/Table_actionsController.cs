using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimescaleApi.Data;
using TimescaleApi.Models;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace TimescaleApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Table_actionsController : Controller
    {
        private List<ValueEntry> _values;

        private readonly AppDbContext _context;
        private readonly ILogger<Table_actionsController> _logger;

        public Table_actionsController(AppDbContext context, ILogger<Table_actionsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpDelete("clear_table_Value")]
        public async Task<IActionResult> ClearAllValues()
        {
            _context.Values.RemoveRange(_context.Values);
            await _context.SaveChangesAsync();
            await _context.Database.ExecuteSqlRawAsync("ALTER SEQUENCE \"Values_Id_seq\" RESTART WITH 1");
            return Ok("All records deleted.");
        }

        [HttpDelete("clear_table_Result")]
        public async Task<IActionResult> ClearAllresults()
        {
            _context.Results.RemoveRange(_context.Results);
            await _context.SaveChangesAsync();
            await _context.Database.ExecuteSqlRawAsync("ALTER SEQUENCE \"Results_Id_seq\" RESTART WITH 1");
            return Ok("All records deleted.");
        }
    }
}
