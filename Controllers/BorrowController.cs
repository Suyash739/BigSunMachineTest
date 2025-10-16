using BigSunWorldMachineTest.BAL;
using BigSunWorldMachineTest.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BigSunWorldMachineTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowController : ControllerBase
    {
        private readonly IBookBaL BAL;
        public BorrowController(IBookBaL BAL) { this.BAL = BAL; }
        [HttpPost]
        public async Task<IActionResult> BorrowBook(BorrowBookDto dto) 
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                int availablecopies = await BAL.BorrowBook(dto);
                return Ok($"pending copies are {availablecopies}");
            }
            catch (Exception ex)
            {

                if (ex.Message.Contains("Their are no copies of books are avialable"))
                    return Conflict(new { message = ex.Message });
                return StatusCode(500, new { message = ex.Message });
            }
            
        }
    }
}
