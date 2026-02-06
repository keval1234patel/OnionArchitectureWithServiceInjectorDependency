using System;
using System.Collections.Generic;
using System.Text;

namespace Onion.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }
        int Complete();
    }
}
