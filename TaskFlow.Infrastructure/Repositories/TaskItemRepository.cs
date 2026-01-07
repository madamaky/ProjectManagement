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
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly TaskFlowDbContext _context;

        public TaskItemRepository(TaskFlowDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TaskItem taskItem) => await _context.Tasks.AddAsync(taskItem);
        public async Task<TaskItem?> GetByIdAsync(int id) => await _context.Tasks.FindAsync(id);
        public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId)
            => await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();
    }
}
