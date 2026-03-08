using BlitzFlug.Data;
using BlitzFlug.Repositories;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;

namespace BlitzFlug.Models
{
    public class TicketMother
    {
        private ITicketRepository<Ticket> _db;

        public TicketMother()
        {
            _db = new TicketRepository();
        }

        public TicketMother(ITicketRepository<Ticket> db)
        {
            _db = db;
        }

        public TicketMother(BlitzFlugContext context)
        {
            _db = new TicketRepository(context);
        }

        public Ticket SpecialTicketId(Int64 id)
        {
            return new Ticket(this._db)
            {
                Id = id,
                FlightId = 4,
                OrderId = 3,
                Row = 3,
                Place = 'B',
                Class = "бизнес",
                Refund = true,
                Price = 10000
            };
        }

        public Ticket SpecialFlightId(Int64 flightId)
        {
            return new Ticket(this._db)
            {
                Id = 5,
                FlightId = flightId,
                OrderId = 3,
                Row = 3,
                Place = 'B',
                Class = "бизнес",
                Refund = true,
                Price = 10000
            };
        }
        public Ticket NormalTicket()
        {
            return new Ticket(this._db)
            {
                Id = 3,
                FlightId = 4,
                OrderId = 3,
                Row = 3,
                Place = 'B',
                Class = "бизнес",
                Refund = true,
                Price = 10000
            };
        }
    }
}
