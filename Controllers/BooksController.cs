using BigSunWorldMachineTest.BAL;
using BigSunWorldMachineTest.DTO;
using BigSunWorldMachineTest.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BigSunWorldMachineTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookBaL BAL;
        public BooksController(IBookBaL BAL) { this.BAL = BAL; }

        [HttpPost("AddBook")]
        public async Task<IActionResult> AddNewBook(AddBookDto dto) 
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await BAL.addbooks(dto);
                return Ok("Book added Successfully");

            }
            catch (Exception ex) 
            {
                if (ex.Message.Contains("unique"))
                    return Conflict(new { message = ex.Message });
                return StatusCode(500, new { message = ex.Message });
            }

        }

        [HttpGet("GetAllBooks")]
        public async Task<IActionResult> GetAllBooks()
        {
            var result = await BAL.GetAllBooks();
            return Ok(result);
        }


    }
}
