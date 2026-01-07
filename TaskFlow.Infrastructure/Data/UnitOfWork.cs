using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Infrastructure.Repositories;

namespace TaskFlow.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private IUserRepository? _users;
        private IProjectRepository? _projects;
        private ITaskItemRepository? _tasks;

        private readonly TaskFlowDbContext _context;
        public UnitOfWork(TaskFlowDbContext context)
        {
            _context = context;
        }

        public IUserRepository Users => _users ??= new UserRepository(_context);
        public IProjectRepository Projects => _projects ??= new ProjectRepository(_context);
        public ITaskItemRepository Tasks => _tasks ??= new TaskItemRepository(_context);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
