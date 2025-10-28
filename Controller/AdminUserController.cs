using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System;
using api.Mappers;
using api.Dtos;
using Microsoft.EntityFrameworkCore.Update.Internal; 
namespace api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Produces("application/json")]
    
    public class AdminUserController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public AdminUserController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpPost("user/add")]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddUserAsync([FromBody] User user)
        {
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == user.UserId);
            if (currentUser != null)
            {
                return Conflict($"User with ID {user.UserId} already exists.");
            }

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserByIdAsync([FromRoute] Guid userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId.ToString());
            if (user == null)
                return NotFound($"User with ID {userId} not found.");

            return Ok(user);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        [HttpPut("user/update")]
        public async Task<IActionResult> UpdateUserAsync([FromBody] User user)
        {
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == user.UserId);
            if (currentUser == null)
                return NotFound($"User with ID {user.UserId} not found.");

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpDelete("user/delete/{userId}")]
        public async Task<IActionResult> DeleteUserAsync([FromRoute] Guid userId)
        {
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId.ToString());
            if (currentUser == null)
                return NotFound($"User with ID {userId} not found.");

            _context.Users.Remove(currentUser);
            await _context.SaveChangesAsync();
            return Ok($"Deleted user with ID {userId}.");
        }

        [HttpGet("Bill")]
        public async Task<IActionResult> GetAllBillsAsync()
        {
            var bills = await _context.Bills.ToListAsync();
            return Ok(bills);
        }

        [HttpGet("bill/{billId}")]
        public async Task<IActionResult> GetBillByIdAsync([FromRoute] string billId)
        {
            var bill = await _context.Bills.FirstOrDefaultAsync(b => b.BillID == billId);
            if (bill == null)
                return NotFound($"Bill with ID {billId} not found.");

            return Ok(bill);
        }

        [HttpGet("bills/user/{userId}")]
        public async Task<IActionResult> GetBillsByUserIdAsync([FromRoute] Guid userId)
        {
            var bills = await _context.Bills.Include(b=>b.User).Where(b => b.User.UserId == userId.ToString()).ToListAsync();
            return Ok(bills);
        }

        [HttpPut("bill/update")]
        public async Task<IActionResult> UpdateBillAsync([FromBody] Bill bill)
        {
            var currentBill = await _context.Bills.FirstOrDefaultAsync(b => b.BillID == bill.BillID);
            if (currentBill == null)
                return NotFound($"Bill with ID {bill.BillID} not found.");

            _context.Bills.Update(bill);
            await _context.SaveChangesAsync();
            return Ok(bill);
        }

        [HttpDelete("bill/delete/{billId}")]
        public async Task<IActionResult> DeleteBillAsync([FromRoute] string billId)
        {
            var currentBill = await _context.Bills.FirstOrDefaultAsync(b => b.BillID == billId);
            if (currentBill == null)
                return NotFound($"Bill with ID {billId} not found.");

            _context.Bills.Remove(currentBill);
            await _context.SaveChangesAsync();
            return Ok($"Deleted bill with ID {billId}.");
        }

        [HttpPut("bill/calculate/{billId}")]
        public async Task<IActionResult> CalculateBillAsync([FromRoute] string billId, [FromQuery] bool statusPayment)
        {
            var currentBill = await _context.Bills.FirstOrDefaultAsync(b => b.BillID == billId);
            if (currentBill == null)
                return NotFound($"Bill with ID {billId} not found.");

            currentBill.StatusPayment = statusPayment;
            _context.Bills.Update(currentBill);
            await _context.SaveChangesAsync();
            return Ok(currentBill);
        }
    }
}
