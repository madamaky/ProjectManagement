using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.DTOs.Tasks;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Services
{
    public interface ITaskItemService
    {
        Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto);
        Task<IEnumerable<TaskItemDto>> GetByProjectAsync(int projectId);
        Task<TaskItemDto?> GetByIdAsync(int id);
    }
}
