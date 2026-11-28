using ServiceTracker.Contracts.DTOs.Services;
using ServiceTracker.Domain.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Contracts.Interfaces
{
    public interface IUserService
    {
        Task<ApplicationUser?> GetByIdAsync(string id);
        Task<IEnumerable<ApplicationUser>> GetAllAsync(string actualUserId);
        Task ActivateAsync(string id);
        Task DeactivateAsync(string id);
    }
}
