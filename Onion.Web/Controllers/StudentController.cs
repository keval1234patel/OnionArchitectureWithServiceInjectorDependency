using Microsoft.AspNetCore.Mvc;
using Onion.Domain.Models;
using Onion.Service;

namespace Onion.Web.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentService> logger;

        public StudentController(IStudentService studentService, ILogger<StudentService> logger)
        {
            _studentService = studentService;
            this.logger = logger;
        }

        [HttpPost]
        public IActionResult Create(Students student) => Ok(_studentService.CreateStudent(student));

        [HttpGet("{id}")]
        public IActionResult Get(int id) => Ok(_studentService.GetStudent(id));

        [HttpGet]
        public IActionResult Get2(int id) => Ok("I am static method");

    }
}
