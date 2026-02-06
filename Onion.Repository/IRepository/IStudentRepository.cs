using Onion.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion.Repository.IRepository
{
    public interface IStudentRepository
    {
        Students GetById(int id);
        IEnumerable<Students> GetAll();
        void Add(Students student);
    }
}
