using BigSunWorldMachineTest.BAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BigSunWorldMachineTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IBookBaL BAL;
        public ReportsController(IBookBaL BAL) { this.BAL = BAL; }
        [HttpGet("TopBorrowed")]
        public async Task<IActionResult> TopBorrowed() 
        {
            var top5 = await BAL.TopBorrowed();
            return Ok(top5);
        }


        [HttpGet("OverDue")]
        public async Task<IActionResult> OverDue()
        {
            var overdue = await BAL.OverDue();
            return Ok(overdue);
        }
    }
}
