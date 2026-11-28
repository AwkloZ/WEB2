using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using lab4.Models;

namespace lab4.Data
{
    public class lab4Context : DbContext
    {
        public lab4Context (DbContextOptions<lab4Context> options)
            : base(options)
        {
        }

        public DbSet<lab4.Models.book> book { get; set; } = default!;
    }
}
