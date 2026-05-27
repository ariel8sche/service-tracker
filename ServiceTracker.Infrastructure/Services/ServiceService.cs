using Microsoft.EntityFrameworkCore;
using ServiceTracker.Contracts.DTOs.Services;
using ServiceTracker.Contracts.Interfaces;
using ServiceTracker.Domain.Entities;
using ServiceTracker.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Infrastructure.Services
{
    public class ServiceService : IServiceService
    {
        private readonly ApplicationDbContext _context;

        public ServiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceDto> CreateAsync(CreateServiceDto dto)
        {
            var exists = await _context.Services.AnyAsync(s => s.Name == dto.Name);

            if (exists)
                throw new Exception("El servicio ya existe.");

            var service = new Domain.Entities.Service
            {
                Name = dto.Name,
                Image = dto.Image
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return MapToDto(service);
        }

        public async Task DeleteAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
                throw new Exception("Servicio no encontrado.");

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ServiceDto>> GetAllAsync()
        {
            return await _context.Services
                .Select(s => new ServiceDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Image = s.Image,
                        IsActive = s.IsActive
                })
                .ToListAsync();
        }

        public async Task<ServiceDto> GetByIdAsync(int id)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
                throw new Exception("Servicio no encontrado.");

            return MapToDto(service);
        }

        public async Task UpdateAsync(UpdateServiceDto dto)
        {
            var service = await _context.Services.FindAsync(dto.Id);

            if (service == null)
                throw new Exception("Servicio no encontrado.");

            var exists = await _context.Services
                .AnyAsync(s => s.Name == dto.Name && s.Id != dto.Id);

            if (exists)
                throw new Exception("Ya existe otro servicio con ese nombre.");

            service.Name = dto.Name;

            if (!string.IsNullOrEmpty(dto.Image))
            {
                service.Image = dto.Image;
            }

            await _context.SaveChangesAsync();
        }

        // =========================
        // MAPPING
        // =========================
        private static ServiceDto MapToDto(Domain.Entities.Service service)
        {
            return new ServiceDto
            {
                Id = service.Id,
                Name = service.Name,
                Image = service.Image,
                IsActive = service.IsActive
            };
        }


        // =========================
        // SOFT DELETE (ACTIVATE/DEACTIVATE)
        // =========================
        public async Task ActivateAsync(int id)
        {
            var service = await _context.Services
               .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
                throw new Exception("Servicio no encontrado.");

            service.IsActive = true;

            await _context.SaveChangesAsync();
        }

        public async Task DeactivateAsync(int id)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
                throw new Exception("Servicio no encontrado.");

            service.IsActive = false;

            await _context.SaveChangesAsync();
        }
    }
}
