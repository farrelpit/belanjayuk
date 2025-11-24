using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BelanjaYukAPI.Data;
using BelanjaYukAPI.Models;
using System.Threading.Tasks;

namespace BelanjaYukAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

                [HttpGet]
        public async Task<IActionResult> GetPayments()
        {
            var payments = await _context.LtPayments
                .Where(p => p.IsActive == true)
                .ToListAsync();
            return Ok(payments);
        }

                [HttpGet("{id}")]
        public async Task<IActionResult> GetPayment(string id)
        {
            var p = await _context.LtPayments.FindAsync(id);
            if (p == null || p.IsActive != true) return NotFound();
            return Ok(p);
        }
    }
}
