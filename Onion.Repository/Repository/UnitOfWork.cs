using Microsoft.Extensions.DependencyInjection;
using Onion.Domain.Data;
using Onion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion.Repository.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        // Backing fields for lazy loading
        private IStudentRepository _students;

        public UnitOfWork(ApplicationDbContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        // Lazy instantiation using ServiceProvider
        public IStudentRepository Students
        {
            get
            {
                return _students ??= _serviceProvider.GetRequiredService<IStudentRepository>();
            }
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
