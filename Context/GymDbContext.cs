using GymProject.Entites;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymProject.Context
{
    public class GymDbContext : DbContext
    {
<<<<<<< HEAD
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
=======
        public GymDbContext(DbContextOptions<GymDbContext> Options): base(Options)
        {
            
>>>>>>> friend/Gym05
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }

        public DbSet<Memberships> Memberships { get; set; }

        public DbSet<Plan> Plans { get; set; }

        public DbSet<Session> sessions { get; set; }
        }
}
