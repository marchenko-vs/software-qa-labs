using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.Data.SqlClient;

namespace BlitzFlug.Repositories
{
    public class TicketRepository : ITicketRepository<Ticket>
    {
        private readonly BlitzFlugContext _context;

        private string _connectionString;
        private string _connectionInfo;
        private string _userInfo;

        public TicketRepository()
        {
            this._connectionInfo = Startup.ConnectionString;
            var currentUser = SingletonUser.GetInstance();

            if (null == currentUser)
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

        public TicketRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public TicketRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public Ticket? Read(Int64 id)
        {
            return _context.Tickets.Find(id);
        }

        public IEnumerable<Ticket> ReadByFlightId(Int64 flightId)
        {
            return _context.Tickets.Where(p => p.FlightId == flightId);
        }

        public IEnumerable<Ticket> ReadAll()
        {
            return _context.Tickets;
        }

        public IEnumerable<Ticket> ReadByClass(Int64 flightId, string className)
        {
            return _context.Tickets.Where(p => p.FlightId == flightId &&
                                               p.Class == className &&
                                               p.OrderId != 0);
        }

        public void Update(Ticket item)
        {
            _context.Tickets.Update(item);
        }

        public void Create(Ticket item)
        {
            _context.Tickets.Add(item);
        }

        public void Delete(Int64 id)
        {
            Ticket? item = _context.Tickets.Find(id);

            if (null != item)
                _context.Tickets.Remove(item);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
