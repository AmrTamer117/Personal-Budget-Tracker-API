using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Personal_Budget_Tracker_Api.DTO;
using Personal_Budget_Tracker_Api.Services;
using System.Security.Claims;

namespace Personal_Budget_Tracker_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService transactionService;
        private Guid UserId
        {
            get
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return Guid.TryParse(idClaim, out var guid) ? guid : Guid.Empty;
            }
        }

        public TransactionsController(ITransactionService transactionService)
        {
            this.transactionService = transactionService;
            
            
        }
        [HttpGet]
        public async Task<IActionResult> Getall()
        {
            if (UserId == Guid.Empty) return Unauthorized();

           

            var transactions = await transactionService.GetAllAsync(UserId);
            if (transactions == null || !transactions.Any())
            {
                return NotFound("No transactions found.");
            }

           

            return Ok(transactions);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransactionbyid(int id)
        {
         
            var transaction = await transactionService.GetByIdAsync(id,UserId);
            if (transaction == null)
            {
                return NotFound("Transaction not found in database");
            }

           
           
            return Ok(transaction);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, TransactionsRequestDTO request)
        {
            if (UserId == Guid.Empty) return Unauthorized();

            

            bool IsEdited = await transactionService.Edit(id, request,UserId);
            if (IsEdited)
            { 
                return Ok();
            }
            return BadRequest("Invalid Transaction.");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            bool IsDeleted = await transactionService.DeleteByIdAsync(id, UserId);
            if (IsDeleted)
            {
                return Ok();
            }
            return BadRequest();


        }
        [HttpPost("Add")]
        public async Task<IActionResult> add(TransactionsRequestDTO request)
        {
            bool IsAdded = await transactionService.Add(request,UserId);
            if (IsAdded)
            {
                return Ok();
            }
            return BadRequest();


        }


    }
}
