using Microsoft.EntityFrameworkCore;
namespace CarApiDatabase.Models
{
    public class Carbrand
    {
    public int Id {get;set;}
    public string? Brand {get;set;}
    public List<Carmodel> Allcarmodel {get;set;} = new();
    
    }

    class CarbrandDb : DbContext
    {
        public CarbrandDb(DbContextOptions option) : base(option){}
        public DbSet<Carbrand> Carbrands {get;set;} = null!;
    }
}
