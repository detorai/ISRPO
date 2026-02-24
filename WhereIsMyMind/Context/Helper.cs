using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhereIsMyMind.Context
{
    public static class Helper
    {
        private static string _connectionString = "Host=localhost;Database=YourDB;Username=postgres;Password=yourpassword";

        public static PostgresContext Create()
        {
            var optionsBuilder = new DbContextOptionsBuilder<PostgresContext>();
            optionsBuilder.UseNpgsql(_connectionString);
            return new PostgresContext(optionsBuilder.Options);
        }
    }

}
