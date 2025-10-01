using IdentityAndDataProtection.Context;
using IdentityAndDataProtection.Models;
using Microsoft.AspNetCore.Identity;
using System;

namespace IdentityAndDataProtection.Repository
{
    public class PasswordService : IPasswordService
    {
        private readonly ContextDb _context;
        private readonly IPasswordHasher<UserEnitity> _passwordHasher;

        public PasswordService(ContextDb context, IPasswordHasher<UserEnitity> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserEnitity> RegisterAsync(string email, string password)
        {
            var user = new UserEnitity 
            {
                Email = email
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
