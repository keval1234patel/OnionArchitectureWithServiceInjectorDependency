using Onion.Domain.Models;
using Onion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion.Service
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public Students CreateStudent(Students student)
        {
            _unitOfWork.Students.Add(student);
            _unitOfWork.Complete(); // Transaction handled here
            return student;
        }

        public Students GetStudent(int id) => _unitOfWork.Students.GetById(id);
    }
}
