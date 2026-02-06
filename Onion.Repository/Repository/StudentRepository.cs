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

        public StudentRepository(ApplicationDbContext context) => _context = context;

        public Students GetById(int id) => _context.Students.Find(id);
        public IEnumerable<Students> GetAll() => _context.Students.ToList();
        public void Add(Students student) => _context.Students.Add(student);
    }
}
