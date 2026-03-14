using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using studentDbRestAPI.Models;

namespace studentDbRestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentDetailController : ControllerBase
    {
        private readonly StudentDbContext context;

        public StudentDetailController(StudentDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<StudentDetail>>> getStudent()
        {
            var data = await context.StudentDetails.ToListAsync();
            if (data == null)
            {
                return BadRequest();
            }
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDetail>> getStudentById(int id)
        {
            var data = await context.StudentDetails.FindAsync(id);
            if( data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<StudentDetail>> createStuentDetailes(StudentDetail studentDetail)
        {
            await context.StudentDetails.AddAsync(studentDetail);
            await context.SaveChangesAsync();
            return Ok(studentDetail);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<StudentDetail>> updateStudent(StudentDetail studentDetail,int id)
        {
            if ( id != studentDetail.Id)
            {
                return NotFound();
            }
            context.Entry(studentDetail).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(studentDetail);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<StudentDetail>> removeStudent(int id)
        {
            var data = await context.StudentDetails.FindAsync(id);
            if(data == null)
            {
                return NotFound();
            }
            context.StudentDetails.Remove(data);
            await context.SaveChangesAsync();
            return Ok(data);
        }
    }
}
