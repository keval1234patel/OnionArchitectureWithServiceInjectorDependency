using Microsoft.AspNetCore.Mvc;
using Onion.Domain.Models;
using Onion.Service;

namespace Onion.Web.Controllers
{
    [ApiController]
    [Route("[controller][action]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService) => _studentService = studentService;

        [HttpPost]
        public IActionResult Create(Students student) => Ok(_studentService.CreateStudent(student));

        [HttpGet("{id}")]
        public IActionResult Get(int id) => Ok(_studentService.GetStudent(id));
    }
}
