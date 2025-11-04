using Microsoft.EntityFrameworkCore;
using AdManagementMVC.Models;
using System.Collections.Generic;

namespace AdManagementMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ad> Ads { get; set; }
    }
}