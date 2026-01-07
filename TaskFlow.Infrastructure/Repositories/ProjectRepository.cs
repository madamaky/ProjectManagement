using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly TaskFlowDbContext _context;

        public ProjectRepository(TaskFlowDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Project project) => await _context.Projects.AddAsync(project);

        public async Task<IEnumerable<Project>> GetAllAsync() 
            => await _context.Projects
            .Include(p => p.Owner)
            //.Include(p => p.Tasks)
            .ToListAsync();

        public async Task<Project?> GetByIdAsync(int id)
            => await _context.Projects
            .Include(p => p.Owner)
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
