using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Projects;
using TaskFlow.Application.Exceptions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateProjectDto> _validator;

        public ProjectService(IUnitOfWork unitOfWork, IValidator<CreateProjectDto> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
        {
            await _validator.CustomValidateAsync(dto);

            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                OwnerId = dto.OwnerId
            };

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                OwnerName = project.Owner.Name,
                TaskCount = project.Tasks.Count
            };
        }

        public async Task<IEnumerable<ProjectDto>> GetAllAsync()
        {
            var projects = await _unitOfWork.Projects.GetAllAsync();

            return projects.Select(project => new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                OwnerName = project.Owner.Email,
                TaskCount = project.Tasks.Count
            });
        }

        public async Task<ProjectDto?> GetByIdAsync(int id)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            if (project == null)
                throw new NotFoundException($"Project with ID {id} not found");

            return new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                OwnerName = project.Owner.Email,
                TaskCount = project.Tasks.Count
            };
        }
    }
}
