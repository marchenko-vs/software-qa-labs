using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.Data.SqlClient;

namespace BlitzFlug.Repositories
{
    public class FlightRepository : IFlightRepository<Flight>
    {
        private string _connectionString;
        private string _connectionInfo;
        private string _userInfo;

        private readonly BlitzFlugContext _context;

        public FlightRepository()
        {
            this._connectionInfo = Startup.ConnectionString;
            var currentUser = SingletonUser.GetInstance();

            if (null == currentUser || null == currentUser.UserInfo)
            {
                this._userInfo = Startup.CustomerData;
            }
            else if ("customer" == currentUser.UserInfo.Role)
            {
                this._userInfo = Startup.CustomerData;
            }
            else if ("moderator" == currentUser.UserInfo.Role)
            {
                this._userInfo = Startup.ModeratorData;
            }
            else
            {
                this._userInfo = Startup.AdminData;
            }

            this._connectionString = this._connectionInfo + this._userInfo;
        }

        public FlightRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public IEnumerable<Flight> ReadAll()
        {
            return _context.Flights;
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

        public IEnumerable<Flight> ReadWithFilters(string departurePoint, string arrivalPoint, DateTime departureDate)
        {
            return _context.Flights.Where(p => p.DeparturePoint == departurePoint &&
                                          p.ArrivalPoint == arrivalPoint && 
                                          p.DepartureDateTime == departureDate);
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
