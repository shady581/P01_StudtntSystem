using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudtntSystem { 

    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<HomeWorkSubmission> HomeWorkSubmissions { get; set; }
        public DbSet<Resouce> Resouces { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Data Source=.;Initial Catalog=StudentSystem;Integrated Security=True;Connect Timeout=30;" +
                "Encrypt=True;TrustServerCertificate=True;"
            );
        }
    }
}
