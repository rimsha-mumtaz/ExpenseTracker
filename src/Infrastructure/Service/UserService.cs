using ExpenseTracker.Application.Common.Interfaces.IRepository;
using ExpenseTracker.Application.Common.Interfaces.IService;
using ExpenseTracker.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Infrastructure.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public User ValidateUserCredentials(string username, string password)
        {
            // TO DO: improve user credential validation logic
            LoggerHelper.LogInformation("Entering this method");
            var user = _userRepository.GetUserByName(username);

            if (user == null)
            {
                // handle BadRequest response in future

                return null;
            }

            else
            {
                var passwordHasher = new PasswordHasher<User>();
                var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
                if (result == PasswordVerificationResult.Success)
                {
                    return user;

                }
            }

            return user;
        }

        public User ValidateUsername(string username)
        {
            // TO DO: improve user credential validation logic
            var user = _userRepository.GetUserByName(username);

            if (user == null)
            {
                // handle BadRequest response in future
                return null;
            }

            return user;
        }

        public async Task<bool> RegisterNewUserAsync(string username, string password)
        {
            var passwordHasher = new PasswordHasher<User>();

            string passhashed = passwordHasher.HashPassword(new User() { Name = username, PasswordHash = password }, password);
            try
            {
                await _userRepository.AddAsync(new User() { Name = username, PasswordHash = passhashed });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

            return true;
        }


    }
}
