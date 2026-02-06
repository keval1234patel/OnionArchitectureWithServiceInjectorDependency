using Microsoft.Extensions.Logging;
using Onion.Domain.Data;
using Onion.Domain.Models;
using Onion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion.Repository.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentRepository> logger;

        public StudentRepository(ApplicationDbContext context, ILogger<StudentRepository> logger)
        {
            _context = context;
            this.logger = logger;
        }

        public Students GetById(int id) => _context.Students.Find(id);
        public IEnumerable<Students> GetAll() => _context.Students.ToList();
        public void Add(Students student) => _context.Students.Add(student);
    }
}
