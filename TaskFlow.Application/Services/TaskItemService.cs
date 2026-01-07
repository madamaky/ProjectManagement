using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs.Tasks;
using TaskFlow.Application.Exceptions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services
{
    public class TaskItemService : ITaskItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateTaskItemDto> _validator;

        public TaskItemService(IUnitOfWork unitOfWork, IValidator<CreateTaskItemDto> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto)
        {
            await _validator.CustomValidateAsync(dto);

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                ProjectId = dto.ProjectId
            };

            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(task);
        }

        public async Task<IEnumerable<TaskItemDto>> GetByProjectAsync(int projectId)
        {
            var tasks = await _unitOfWork.Tasks.GetByProjectIdAsync(projectId);
            return tasks.Select(MapToDto);
        }

        public async Task<TaskItemDto?> GetByIdAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task == null)
                throw new NotFoundException($"Task with ID {id} not found");

            return MapToDto(task);
        }



        private static TaskItemDto MapToDto(TaskItem task)
        {
            return new TaskItemDto
            {
                Id = task.Id,
                Title = task.Title,
                IsCompleted = task.IsCompleted
            };
        }
    }
}
