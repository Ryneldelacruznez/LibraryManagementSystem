using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Data
{
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Author> Authors { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Borrow> Borrows { get; set; } = null!;
        public DbSet<Repository> Repositories { get; set; } = null!;
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<LibraryManagementSystem.Features.Data.Models.Author>()
                    .HasMany(a => a.Books)
                    .WithOne(b => b.Author)
                    .HasForeignKey(b => b.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<LibraryManagementSystem.Features.Data.Models.Book>()
                    .HasIndex(b => b.Title);

                modelBuilder.Entity<LibraryManagementSystem.Features.Data.Models.Borrow>()
                    .HasOne(b => b.Book)
                    .WithMany()
                    .HasForeignKey(b => b.BookId);

                modelBuilder.Entity<LibraryManagementSystem.Features.Data.Models.Borrow>()
                    .HasOne(b => b.User)
                    .WithMany()
                    .HasForeignKey(b => b.UserId);

                modelBuilder.Entity<LibraryManagementSystem.Features.Data.Models.Repository>()
                    .HasIndex(r => r.Name);
            }
        }
    }
