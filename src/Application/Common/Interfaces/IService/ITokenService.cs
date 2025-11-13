using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Common.Interfaces.IService
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}