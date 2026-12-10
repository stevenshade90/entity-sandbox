namespace basic_database_setup
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
        static void SampleSaveCHanges()
        {
            using ApplicationDbContext context = new ApplicationDbContext(new DbContextOptions<ApplicationDbContext>());
            //var entity = new { Name = "Sample" };
            //context.Add(entity);
            context.SaveChanges();
        }
    }
}
