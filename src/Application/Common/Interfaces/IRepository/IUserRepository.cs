using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Common.Interfaces.IRepository
{
    public interface IUserRepository
    {
        // Task<User?> GetById(int id);
        User GetUserByName(string username);
        Task AddAsync(User user);
    }
}