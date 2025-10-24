using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Models;

namespace StudentCrudApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Email> Emails { get; set; }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
                .Property(s => s.gender)
                .HasConversion<string>();

            modelBuilder.Entity<Email>()
                .Property(e => e.email_type)
                .HasConversion<string>();

            modelBuilder.Entity<Phone>()
                .Property(p => p.phone_type)
                .HasConversion<string>();

            modelBuilder.Entity<Email>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Emails)
                .HasForeignKey(e => e.student_id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Phone>()
                .HasOne(p => p.Student)
                .WithMany(s => s.Phones)
                .HasForeignKey(p => p.student_id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Address>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Addresses)
                .HasForeignKey(a => a.student_id)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
