using Onion.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion.Service
{
    public interface IStudentService
    {
        Students CreateStudent(Students student);
        Students GetStudent(int id);
    }
}
