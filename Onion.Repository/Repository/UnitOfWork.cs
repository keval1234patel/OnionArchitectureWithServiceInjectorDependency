using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<UnitOfWork> logger;

        // Backing fields for lazy loading
        private IStudentRepository _students;

        public UnitOfWork(ApplicationDbContext context, IServiceProvider serviceProvider, ILogger<UnitOfWork> logger)
        {
            _context = context;
            _serviceProvider = serviceProvider;
            this.logger = logger;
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
