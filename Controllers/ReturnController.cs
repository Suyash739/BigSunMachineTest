using BigSunWorldMachineTest.BAL;
using BigSunWorldMachineTest.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BigSunWorldMachineTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnController : ControllerBase
    {
        private readonly IBookBaL BAL;
        public ReturnController(IBookBaL BAL) { this.BAL = BAL; }

        [HttpPost]
        public async Task<IActionResult> ReturnBook(ReturnBookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                int availablecopies = await BAL.ReturnBook(dto);
                return Ok($"pending copies are {availablecopies}");
            }
            catch (Exception ex)
            {

                if (ex.Message.Contains("No active borrow record for this member and book"))
                    return Conflict(new { message = ex.Message });
                return StatusCode(500, new { message = ex.Message });
            }
        }

    }
}
