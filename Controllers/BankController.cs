using BankApi.Data;
using BankApi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankDetail(BankDbContext context) : ControllerBase
    {
        
        private readonly BankDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<List<Bank>>> GetAllBankDetails()
        {
            return Ok(await _context.Banks
                .ToListAsync());
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<Bank>> GetAllBankDetails( int id )
        {
            var bankDetails = await _context.Banks.FindAsync(id);
            if (bankDetails == null)
            {
                return NotFound();
            }
            return Ok(bankDetails);
        }

        [HttpPost]
        public async Task<ActionResult<Bank>> AddBankDetails(Bank newDetail)
        {
            if (newDetail == null)
            {
                return BadRequest();
            }
            _context.Banks.Add(newDetail);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAllBankDetails), new { id = newDetail.Id }, newDetail);
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult> UpdateBankDetails(int id, Bank updatedDetail)
        {
            if (id != updatedDetail.Id)
            {
                return BadRequest();
            }
            var existingDetail = await _context.Banks.FindAsync(id);
            if (existingDetail == null)
            {
                return NotFound();
            }
            existingDetail.AccountHolderName = updatedDetail.AccountHolderName;
            existingDetail.AccountNumber = updatedDetail.AccountNumber;
            existingDetail.AccountType = updatedDetail.AccountType;
            existingDetail.BankName = updatedDetail.BankName;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<ActionResult> DeleteBankDetails(int id)
        {
            var existingDetail = await _context.Banks.FindAsync(id);
            if (existingDetail == null)
            {
                return NotFound();
            }
            _context.Banks.Remove(existingDetail);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
