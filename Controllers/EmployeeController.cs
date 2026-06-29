using Microsoft.AspNetCore.Mvc;
using EmployeeWebApi.DAL;
using EmployeeWebApi.Models;

namespace EmployeeWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Iska matlab URL hoga: api/Employee
    public class EmployeeController : ControllerBase
    {
        private readonly MyAppDbContext _context;

        // Constructor: Yahan hum apne DbContext ko controller mein le rahe hain
        public EmployeeController(IConfiguration configuration)
        {
            _context = new MyAppDbContext(configuration);
        }

        // POST API: Jo data received karegi aur database mein bhejegi
        [HttpPost]
        public IActionResult CreateEmployee([FromBody] Employee emp)
        {
            if (emp == null)
            {
                return BadRequest("Employee ka data khali hai!");
            }

            bool result = _context.InsertEmployee(emp);

            if (result)
            {
                return Ok(new { message = "Employee database mein successfully save ho gaya! 🎉" });
            }
            else
            {
                return StatusCode(500, "Oops! Data save karne mein koi dikkat aayi.");
            }
        }
    }
}