using finalasp.Models;
using Microsoft.EntityFrameworkCore;

namespace finalasp
{
    public class studentdb:DbContext

    {
        public studentdb(DbContextOptions<studentdb> options) : base(options)
        {


        }
        public DbSet<student> students { get; set; }

    }
}
