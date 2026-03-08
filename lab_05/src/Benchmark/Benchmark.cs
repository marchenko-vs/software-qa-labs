using AirTickets.BlModels;
using AirTickets.Data;
using AirTickets.Services;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using Microsoft.EntityFrameworkCore;
using Prometheus;
using System.Security.Cryptography;

namespace AirTickets.Benchmark
{
    [HtmlExporter, CsvExporter, RPlotExporter]
    [MemoryDiagnoser]
    [MinColumn, MaxColumn]
    [SimpleJob(launchCount: 1, warmupCount: 1, iterationCount: 100)]
    [IterationTime(500)]
    public class BenchmarkMsSql
    {
        private readonly string _msSqlString = "server=localhost,1433;database=AirTickets;Integrated Security=true;" +
            "Trusted_Connection=false;TrustServerCertificate=true;User Id=sa;Password=pass1234PASS;";

        [Benchmark]
        public List<BlTicket> TestGetById()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_msSqlString)
                .Options;

            using var context = new BlitzFlugContext(options);
            var ticketService = new TicketService(context);

            return ticketService.GetByFlightId(567).ToList();
        }

        [Benchmark]
        public List<BlTicket> TestGetAll()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_msSqlString)
                .Options;

            using var context = new BlitzFlugContext(options);
            var ticketService = new TicketService(context);

            return ticketService.GetAll().ToList();
        }
    }

    [HtmlExporter, CsvExporter, RPlotExporter]
    [MemoryDiagnoser]
    [MinColumn, MaxColumn]
    [SimpleJob(launchCount: 3, warmupCount: 1, iterationCount: 100)]
    [IterationTime(500)]
    public class BenchmarkPostgresql
    {
        private readonly string _postgresqlString = "server=localhost,5432;database=postgres;" +
            "Integrated Security=true;User Id=postgres;Password=password";

        [Benchmark]
        public List<BlTicket> TestGetById()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseNpgsql(_postgresqlString)
                .Options;

            using var context = new BlitzFlugContext(options);
            var ticketService = new TicketService(context);

            return ticketService.GetByFlightId(567).ToList();
        }

        [Benchmark]
        public List<BlTicket> TestGetAll()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseNpgsql(_postgresqlString)
                .Options;

            using var context = new BlitzFlugContext(options);
            var ticketService = new TicketService(context);

            return ticketService.GetAll().ToList();
        }
    }
}
