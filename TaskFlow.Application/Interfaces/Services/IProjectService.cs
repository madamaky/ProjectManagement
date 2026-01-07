using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.DTOs.Projects;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Services
{
    public interface IProjectService
    {
        Task<ProjectDto> CreateAsync(CreateProjectDto dto);
        Task<ProjectDto?> GetByIdAsync(int id);
        Task<IEnumerable<ProjectDto>> GetAllAsync();
    }
}
