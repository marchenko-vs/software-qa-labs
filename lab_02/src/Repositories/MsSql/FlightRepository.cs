using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace BlitzFlug.Repositories
{
    public class FlightRepository : IFlightRepository<Flight>
    {
        private readonly BlitzFlugContext _context;

        public FlightRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public IEnumerable<Flight> ReadAll()
        {
            return _context.Flights.ToList();
        }

        public Flight? Read(Int64 id)
        {
            return _context.Flights.Find(id);
        }

        public void Delete(Int64 id)
        {
            Flight? item = _context.Flights.Find(id);

            if (null != item)
                _context.Flights.Remove(item);
        }

        public IEnumerable<Flight> ReadWithFilters(string? departurePoint, string? arrivalPoint, DateTime? departureDateTime)
        {
            IQueryable<Flight> flights = _context.Flights;
            if (!departurePoint.IsNullOrEmpty())
            {
                flights = flights.Where(p => p.DeparturePoint == departurePoint);
            }
            if (!arrivalPoint.IsNullOrEmpty())
            {
                flights = flights.Where(p => p.ArrivalPoint == arrivalPoint);
            }
            if (departureDateTime.HasValue)
            {
                flights = flights.Where(p => p.DepartureDateTime.Date == departureDateTime.GetValueOrDefault().Date);
            }

            return flights.ToList();

        }

        public void Create(Flight flight)
        {
            _context.Flights.Add(flight);
        }

        public void Update(Flight flight)
        {
            _context.Flights.Update(flight);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
