using Microsoft.EntityFrameworkCore;
using DAL_Celebrity;

namespace DAL_Celebrity_MSSQL
{
    public class Context : DbContext
    {
        private string _connectionString;
        public Context(string connectionString) { _connectionString = connectionString; }
        public Context() { _connectionString = "ваша_строка_по_умолчанию"; }

        public DbSet<Celebrity> Celebrities { get; set; }
        public DbSet<Lifeevent> Lifeevents { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }
    }
}