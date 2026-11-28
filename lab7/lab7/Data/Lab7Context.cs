using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

using lab7;
using lab7.Controllers;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace lab4.Data
{
    public class Lab7Context : DbContext
    {
        public Lab7Context(DbContextOptions<Lab7Context> options)
            : base(options)
        {
        }

        public DbSet<book> book { get; set; }

    }
}