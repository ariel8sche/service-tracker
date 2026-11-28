using ServiceTracker.Contracts.DTOs.Services;
using ServiceTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Contracts.Interfaces
{
    public interface IServiceService
    {
        Task<ServiceDto> CreateAsync(CreateServiceDto dto);
        Task<ServiceDto?> GetByIdAsync(int id);
        Task<IEnumerable<ServiceDto>> GetAllAsync();
        Task UpdateAsync(UpdateServiceDto dto);
        Task DeleteAsync(int id);
        Task ActivateAsync(int id);
        Task DeactivateAsync(int id);
    }
}
