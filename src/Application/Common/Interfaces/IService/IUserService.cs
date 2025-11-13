using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Common.Interfaces.IService
{
    public interface IUserService
    {
        User ValidateUserCredentials(string username, string password);
        User ValidateUsername(string username);
        Task<bool> RegisterNewUserAsync(string username, string password);

    }
}