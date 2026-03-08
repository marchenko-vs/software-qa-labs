using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.Data.SqlClient;

namespace BlitzFlug.Repositories
{
    public class TicketRepository : ITicketRepository<Ticket>
    {
        private readonly BlitzFlugContext _context;

        public TicketRepository()
        {
            _context = null;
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
            return _context.Tickets.Where(p => p.FlightId == flightId).ToList();
        }

        public IEnumerable<Ticket> ReadAll()
        {
            return _context.Tickets;
        }

        public IEnumerable<Ticket> ReadByClass(Int64 flightId, string className)
        {
            return _context.Tickets.Where(p => p.FlightId == flightId &&
                                               p.Class == className &&
                                               p.OrderId != 0).ToList();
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
