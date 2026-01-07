using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Interfaces.Repositories;

namespace TaskFlow.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IProjectRepository Projects { get; }
        ITaskItemRepository Tasks { get; }

        Task<int> SaveChangesAsync();
    }
}
