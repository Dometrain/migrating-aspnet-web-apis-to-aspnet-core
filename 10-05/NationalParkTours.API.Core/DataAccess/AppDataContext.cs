using NationalParkTours.API.DataAccess.Models;

namespace NationalParkTours.API.DataAccess
{
    using System.Data.Entity;

    public partial class AppDataContext : DbContext
    {
        static AppDataContext()
        {
            // This disables EF6's database creation/migration logic
            Database.SetInitializer<AppDataContext>(null);
        }

        public AppDataContext() : base("name=AppDataContext")
        {
            this.Configuration.LazyLoadingEnabled = false;
        }

        public AppDataContext(string connectionString) : base(connectionString)
        {
        }

        public virtual DbSet<AuthorizedApp> AuthorizedApps { get; set; }
        public virtual DbSet<Tour> Tours { get; set; }
        public virtual DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // AuthorizedApp
            modelBuilder.Entity<AuthorizedApp>()
                .Property(e => e.AppToken)
                .IsUnicode(false);
            modelBuilder.Entity<AuthorizedApp>()
                .Property(e => e.AppSecret)
                .IsUnicode(false);

            // Tour
            modelBuilder.Entity<Tour>()
                .Property(e => e.Price)
                .HasPrecision(19, 4);
        }
    }
}
