using Microsoft.EntityFrameworkCore;
using MusicPlaylistManager.Models;

namespace MusicPlaylistManager.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Song> Songs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Song>().HasData(
                new Song { Id = 1, Title = "Bohemian Rhapsody", Artist = "Queen", Genre = "Rock" },
                new Song { Id = 2, Title = "Imagine", Artist = "John Lennon", Genre = "Pop" },
                new Song { Id = 3, Title = "Hotel California", Artist = "Eagles", Genre = "Rock" },
                new Song { Id = 4, Title = "Smells Like Teen Spirit", Artist = "Nirvana", Genre = "Grunge" },
                new Song { Id = 5, Title = "Billie Jean", Artist = "Michael Jackson", Genre = "Pop" }
            );
        }
    }
}
