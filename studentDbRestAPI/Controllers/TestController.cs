using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using studentDbRestAPI.Models;

namespace studentDbRestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly StudentDbContext context;

        public TestController(StudentDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Test>>> getTestDetailes()
        {
            var data = await context.Tests.ToListAsync();
            if (data == null)
            {
                return BadRequest();
            }
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Test>> getTestById(int id)
        {
            var data = await context.Tests.FindAsync(id);
            if(data == null) 
            {
                return BadRequest();
            }
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<Test>> creatTest(Test test)
        {
            await context.Tests.AddAsync(test);
            await context.SaveChangesAsync();
            return Ok(test);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Test>> updateTest(Test test, int id)
        {
            if(id != test.Id)
            {
                return NotFound();
            }
            context.Entry(test).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(test);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Test>> removeTest(int id)
        {
            var data = await context.Tests.FindAsync(id);
            if(data == null)
            {
                return NotFound();
            }
            context.Tests.Remove(data);
            await context.SaveChangesAsync();
            return Ok(data);
        }
    }
}
