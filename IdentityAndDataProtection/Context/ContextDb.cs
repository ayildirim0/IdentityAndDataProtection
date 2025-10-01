using IdentityAndDataProtection.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace IdentityAndDataProtection.Context
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions<ContextDb> options) : base(options)
        {
            
        }
        public DbSet<UserEnitity> Users { get; set; }
    }
}
