namespace basic_database_setup
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Car> Cars { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {       
        }
    }

    public record Car
    {
        public string Color { get; set; }
        public string PetName { get; set; }
        public string MakeId { get; set; }
    }
}