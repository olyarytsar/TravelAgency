using Microsoft.Extensions.Configuration;
using Npgsql;
using System.IO;

namespace TravelAgencyConsole.Db
{
    public class TravelAgencyDb
    {
        private readonly string _connectionString;

        public TravelAgencyDb()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false);

            var config = builder.Build();
            _connectionString = config.GetConnectionString("Default");
        }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}
