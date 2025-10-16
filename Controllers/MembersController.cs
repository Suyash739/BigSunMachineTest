using BigSunWorldMachineTest.BAL;
using BigSunWorldMachineTest.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BigSunWorldMachineTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {

        private readonly IBookBaL BAL;
        public MembersController(IBookBaL BAL) { this.BAL = BAL; }

        [HttpPost("AddMembers")]
        public async Task<IActionResult> AddMember(AddMemberDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await BAL.AddMembers(dto);
                return Ok("Data added sucessfully");

            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("member exist with email and phone number"))
                    return Conflict(new { message = ex.Message });
                return StatusCode(500, new { message = ex.Message });
            }
            
        }
        

    }
}
