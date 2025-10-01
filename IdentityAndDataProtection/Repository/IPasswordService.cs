using IdentityAndDataProtection.Models;
using Microsoft.AspNetCore.Identity;

namespace IdentityAndDataProtection.Repository
{
    public interface IPasswordService
    {
        Task<UserEnitity> RegisterAsync(string email, string password);

    }
}