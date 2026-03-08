using BlitzFlug.Data;
using BlitzFlug.Repositories;
using System.ComponentModel.DataAnnotations;

namespace BlitzFlug.Models
{
    public class Ticket
    {
        private ITicketRepository<Ticket> _db;

        [Key]
        public Int64 Id { get; set; }
        public Int64 FlightId { get; set; }
        public Int64 OrderId { get; set; }
        public int Row { get; set; }
        public char Place { get; set; }
        public string Class { get; set; }
        public bool Refund { get; set; }
        public Decimal Price { get; set; }
        public Order Order { get; set; }
        public Flight Flight { get; set; }
        public List<Service> Services { get; set; }

        public Ticket()
        {
            this.Class = string.Empty;

            var factory = new MsSqlRepositoryFactory();
            //this._db = factory.CreateTicketRepository();
        }

        public Ticket(ITicketRepository<Ticket> db)
        {
            this.Class = string.Empty;
            this._db = db;
        }

        public Ticket(BlitzFlugContext context)
        {
            _db = new TicketRepository(context);
        }

        public Ticket? GetTicketById()
        {
            return _db.Read(this.Id);
        }

        public IEnumerable<Ticket> GetTicketsByClass(Int64 flightId, string className)
        {
            return _db.ReadByClass(flightId, className);
        }

        public IEnumerable<Ticket> GetAvailableTickets(Int64 flightId)
        {
            List<Ticket> tickets = new List<Ticket>();

            try
            {
                tickets = _db.ReadByFlightId(flightId).ToList();
            }
            catch (Exception)
            {
                throw new NoTicketsException("Билеты не найдены!");
            }

            foreach (var ticket in tickets.ToList())
            {
                if (0 != ticket.OrderId)
                {
                    tickets.Remove(ticket);
                }
            }

            return tickets;
        }

        public IEnumerable<Ticket> GetAllTickets()
        {
            return _db.ReadAll().ToList();
        }

        public IEnumerable<Ticket> GetByFlightId()
        {
            return _db.ReadByFlightId(this.FlightId);
        }

        public void BookTicket()
        {
            var currentUser = SingletonUser.GetInstance(new User());
            var order = new Order(currentUser.UserInfo.Id);

            order.AddTicketToOrder();
            order = order.GetActiveOrderByUserId(order.UserId);

            this.OrderId = order.Id;
            _db.Update(this);
            _db.Save();
        }

        public void DeleteTicket()
        {
            _db.Delete(this.Id);
            _db.Save();
        }

        public void UpdateTicket()
        {
            _db.Update(this);

            if (0 == this.OrderId)
            {
                var order = new Order();
                order.DeleteTicketFromOrder(this.Id);
            }

            _db.Save();
        }

        public void InsertTicket()
        {
            _db.Create(this);
            _db.Save();
        }
    }
}
