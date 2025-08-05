using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimescaleApi.Data;
using TimescaleApi.Models;

namespace TimescaleApi.Controllers
{
    public class Upload_and_readController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<Upload_and_readController> _logger;
        public Upload_and_readController(AppDbContext context, ILogger<Upload_and_readController> logger) 
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("Get_data_from_table_Value")]
        public async Task<IActionResult> Get_Value()
        {
            var content = await _context.Values.ToListAsync();

            return Ok(content);
        }

        [HttpGet("Get_data_from_table_Result")]
        public async Task<IActionResult> Result()
        {
            var content = await _context.Results.ToListAsync();

            return Ok(content);
        }

        [HttpPost("Upload_file")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            _logger.LogWarning($"Открытие файла");
            if (file == null || file.Length == 0)
                return BadRequest("File is not selected");

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (fileExtension != ".csv")
                return BadRequest("Only files with the extension are allowed.csv");

            List<string> files = new List<string>();

            using (var readfile = new StreamReader(file.OpenReadStream(),Encoding.UTF8))
            {
                await readfile.ReadLineAsync();
                string line = string.Empty;
                while((line = await readfile.ReadLineAsync()) != null)
                {
                    files.Add(line);
                }
            }

            validation(files, out List<Tuple<DateTime, double, double>> list);

            if (list.Count == 0)
            {
                _logger.LogError($"Ошибка валидации!");
                return BadRequest("Error validation!");
            }
            else _logger.LogInformation($"Валидация прошла успешно!");

            await add_data_in_Value(file.FileName, list);

            await add_data_in_Result(file.FileName,list);

            return Ok($"Data successful upload from {file.FileName}");
        }

        private void validation(List<string> files, out List<Tuple<DateTime, double, double>> list)
        {
            var list_data = new List<Tuple<DateTime, double, double>>();
            bool flag = true;
            var old_date = new DateTime(2000, 1, 1);
            var now_date = DateTime.UtcNow.Date;

            if (files.Count > 1 && files.Count < 10000)
            {

                foreach (var line in files)
                {
                    var arr = line.Split(';');
                    if (!DateTime.TryParse(arr[0], null, DateTimeStyles.AdjustToUniversal, out DateTime datetime))
                    {
                        _logger.LogError($"Ошибка преобразования строки в дату!");
                        flag = false;
                        break;
                    }
                    if (datetime < old_date || datetime > now_date)
                    {
                        _logger.LogError($"Дата {datetime} не удовлетворяет условиям, {datetime} >= {old_date} и {datetime} <= {now_date}!");
                        flag = false;
                        break;
                    }
                    if (!double.TryParse(arr[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double value_1) || !double.TryParse(arr[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double value_2))
                    {
                        _logger.LogError($"Ошибка преобразования строки в число!");
                        flag = false;
                        break;
                    }
                    if (value_1 < 0 || value_2 < 0)
                    {
                        _logger.LogError($"Отрицательные значения не допустимы!");
                        flag = false;
                        break;
                    }
                    list_data.Add(Tuple.Create(datetime, value_1, value_2));
                }
            }
            else flag = false;

            list = flag ? list_data : new List<Tuple<DateTime, double, double>>();
        }


        private async Task<IActionResult> add_data_in_Value(string namefile, List<Tuple<DateTime, double, double>> file_data)
        {

            var old_data_with_same_filename = await _context.Values.Where(x => x.FileName.Equals(namefile)).ToListAsync();

            if (old_data_with_same_filename.Count > 0) _context.Values.RemoveRange(old_data_with_same_filename);

            var new_data_obj = file_data.Select(x => new ValueEntry() { Date = x.Item1, ExecutionTime = x.Item2, Value = x.Item3, FileName = namefile }).ToList();

            await _context.Values.AddRangeAsync(new_data_obj);
            await _context.SaveChangesAsync();

            return Ok("New data in table Value");
        }

        private async Task<IActionResult> add_data_in_Result(string namefile, List<Tuple<DateTime, double, double>> file_data)
        {
            var old_data_with_same_filename = await _context.Results.Where(x => x.FileName.Equals(namefile)).ToListAsync();

            if (old_data_with_same_filename.Count > 0) _context.Results.RemoveRange(old_data_with_same_filename);

            var date_list = new List<DateTime>();
            var time_list = new List<double>();
            var value_list = new List<double>();

            foreach (var item in file_data)
            {
                date_list.Add(item.Item1);
                time_list.Add(item.Item2);
                value_list.Add(item.Item3);
            }

            var date_max = date_list.Max();
            var date_min = date_list.Min();
            var delta_date = (date_max - date_min).TotalSeconds;

            var time_avg = Math.Round(time_list.Average(),4);

            var value_avg = Math.Round(value_list.Average(),4);
            var value_max = value_list.Max();
            var value_min = value_list.Min();

            var sortedValues = value_list.OrderBy(v => v).ToList();
            double medianValue;
            int count = sortedValues.Count;
            if (count % 2 == 1)
                medianValue = sortedValues[count / 2];
            else
                medianValue = (sortedValues[(count / 2) - 1] + sortedValues[count / 2]) / 2.0;
            medianValue = Math.Round(medianValue,4);

            var new_obj = new ResultEntry()
            {
                FileName = namefile,
                TimeDeltaSec = delta_date,
                StartDate = date_min,
                AvgExecutionTime = time_avg,
                AvgValue = value_avg,
                MedianValue = medianValue,
                MaxValue = value_max,
                MinValue = value_min,
            };

            await _context.Results.AddAsync(new_obj);
            await _context.SaveChangesAsync();
            return Ok();
        }

    }
}
