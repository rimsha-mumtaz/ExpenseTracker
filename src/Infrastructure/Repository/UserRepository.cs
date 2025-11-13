using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ExpenseTracker.Application.Common.Interfaces.IRepository;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTracker.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        // parameters
        private readonly ExpenseTrackerDbContext _context;

        public UserRepository(ExpenseTrackerDbContext context)
        {
            _context = context;
        }

        // methods 

        public User GetUserByName(string username)
        {
            return _context.AppUser.FirstOrDefault(u => u.Name == username);
        }
        public async Task AddAsync(User user)
        {
            _context.AppUser.Add(user);
            await _context.SaveChangesAsync();
        }
    }

}
