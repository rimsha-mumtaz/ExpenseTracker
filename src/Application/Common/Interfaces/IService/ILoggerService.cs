using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Common.Interfaces.IService
{
    public interface ILoggerService
    {
        void LogInformation(string message);
        void LogError(string message);
    }
}