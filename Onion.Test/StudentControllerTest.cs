using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Onion.Domain.Models;
using Onion.Repository.IRepository;
using Onion.Service;
using Onion.Web.Controllers;
using Xunit;

namespace Onion.Test
{
    public class StudentControllerTest
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<ILogger<StudentService>> _mockLogger;
        private readonly StudentService _service;
        private readonly StudentController _controller;
        public StudentControllerTest()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockLogger = new Mock<ILogger<StudentService>>();
            _service = new StudentService(_mockUow.Object, _mockLogger.Object);
            _controller = new StudentController(_service, _mockLogger.Object);
        }
        [Fact]
        public void TestGet()
        {
            var dummyStudent = new Students { Id = 1, Name = "Test Student" };
            _mockUow.Setup(u => u.Students.GetById(1)).Returns(dummyStudent);

            var result = _controller.Get(1);

            Assert.NotNull(result);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            Assert.Equal(dummyStudent, okResult.Value);
        }
    }
}
