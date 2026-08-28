using Microsoft.AspNetCore.Mvc;
using Yena_Yedwa_Project.Models;

namespace Yena_Yedwa_Project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : Controller
    {
        private static List<Students> students = new List<Students>
        {
            new Students{Id = 1, Name= "Kamogelo Felicia Monkwe ", Course= " Computer Systems Engineering", Age= 24, Email="kamoM@gmail.com"},
            new Students{Id = 2, Name= "Koketso Lekalakala ", Course= " Fishing Management ", Age= 28, Email="Laks27@gmail.com"}
        };

        [HttpGet]
        public ActionResult<List<Students>> GetAllStudents()
        {
            return Ok(students);
        }

        [HttpGet("{id}")]
        public ActionResult<Students> GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        [HttpPost]
        public ActionResult<Students> AddStudent(Students newStudent)
        {
            newStudent.Id = students.Any() ? students.Max(s => s.Id) + 1 : 1;
            students.Add(newStudent);

            return CreatedAtAction(nameof(GetStudentById), new { id = newStudent.Id }, newStudent);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent( int id, Students updateStudents)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return NotFound();

            student.Name = updateStudents.Name;
            student.Course= updateStudents.Course;
            student.Age= updateStudents.Age;
            student.Email= updateStudents.Email;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            students.Remove(student);
            return NoContent();
        }
    }
    
}
