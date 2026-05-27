using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceTracker.Contracts.DTOs.Services;
using ServiceTracker.Contracts.Interfaces;
using ServiceTracker.Domain.Identity;
using ServiceTracker.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UserService(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        public async Task<IEnumerable<ApplicationUser>> GetAllAsync(string actualUserId)
        {
            return await _context.Users.Where(u => u.Id != actualUserId).ToListAsync();
        }

        public async Task<ApplicationUser?> GetByIdAsync(string userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task ActivateAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user != null)
            {
                user.LockoutEnd = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeactivateAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user != null)
            {
                user.LockoutEnd = DateTime.Now.AddYears(100);
                await _context.SaveChangesAsync();
            }
        }

    }
}
