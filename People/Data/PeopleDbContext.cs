using Microsoft.EntityFrameworkCore;

using People.Models;
using System;
using System.Collections.Generic;
using System.Text;
namespace People.Data
{
    public class PeopleDbContext : DbContext
    {
        public DbSet<Person> people { get; set; } //Representa una tabla de la base de datos
    public PeopleDbContext(DbContextOptions<PeopleDbContext>
    options) : base(options) //Constructor
        {
        }
    }
}