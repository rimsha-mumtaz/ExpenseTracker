using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ExpenseTracker.Application.Common.Interfaces.IService;
using ExpenseTracker.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTracker.Infrastructure.Service
{
    public class LoggerService : ILoggerService
    {
        public void LogInformation(string message)
        {
            LoggerHelper.LogInformation(message);
        }
        public void LogError(string message)
        {
            LoggerHelper.LogError(message);
        }

    }
}
