using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using studentDbRestAPI.Models;

namespace studentDbRestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentDbContext context;

        public StudentController(StudentDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Student>>> getStudent()
        {
            var data = await context.Students.ToListAsync();
            if(data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> getStudentById(int id)
        {
            var data = await context.Students.FindAsync(id);
            if(data == null)
            {
                return BadRequest();
            }
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<Student>> createStudent(Student student)
        {
            await context.Students.AddAsync(student);
            await context.SaveChangesAsync();
            return Ok(student);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Student>> updatestudent(Student student,int id)
        {
            if(id != student.Id)
            {
                return NotFound();
            }
            context.Entry(student).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(student);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Student>> removeStudent(int id)
        {
            var data = await context.Students.FindAsync(id);
            if ( data == null) 
            {
                return BadRequest();
            }
            context.Students.Remove(data);
            await context.SaveChangesAsync();
            return Ok(data);
        }
    }
}
