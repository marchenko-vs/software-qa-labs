using BlitzFlug.Data;
using BlitzFlug.Repositories;
using System.Diagnostics;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BlitzFlug.Models
{
    public class Order
    {
        private IOrderRepository<Order> _db;

        public Int64 Id { get; set; }
        public Int64 UserId { get; set; }
        public string Status { get; set; }
        public User User { get; set; }
        public List<Ticket> Tickets { get; set; } = new();

        public Order()
        {
            this.Status = string.Empty;

            var factory = new MsSqlRepositoryFactory();
            //this._db = factory.CreateOrderRepository();
        }

        public Order(IOrderRepository<Order> db)
        {
            this.Status = string.Empty;

            var factory = new MsSqlRepositoryFactory();
            this._db = db;
        }

        public Order(BlitzFlugContext context)
        {
            _db = new OrderRepository(context);
        }

        public Order(Int64 userId)
        {
            this.UserId = userId;
            this.Status = "создан";

            var factory = new MsSqlRepositoryFactory();
            //this._db = factory.CreateOrderRepository();
        }

        public Order GetActiveOrderByUserId(Int64 userId)
        {
            return this._db.ReadActiveByUserId(userId);
        }

        public void AddTicketToOrder()
        {
            List<Order> orders = this._db.ReadByUserId(this.UserId).ToList();

            if (0 == orders.Count || "оплачен" == orders.ToList()[orders.ToList().Count - 1].Status)
            {
                this._db.Create(this.UserId);
            }
        }

        public IEnumerable<OrderedTicket> GetOrder(Int64 userId)
        {
            return new List<OrderedTicket>();
        }

        public void DeleteTicketFromOrder(Int64 ticketId)
        {
            _db.DeleteTicketFromOrder(ticketId);
        }

        public void ClearOrder()
        {
            var currentUser = SingletonUser.GetInstance(new User());
            Int64 userId = currentUser.UserInfo.Id;

            IEnumerable<Order> orders = this._db.ReadByUserId(userId);
            List<Order> ordersList;

            if (null != orders && "оплачен" != orders.ToList()[orders.ToList().Count - 1].Status)
            {
                ordersList = this._db.ReadByUserId(userId).ToList();

                IEnumerable<OrderedTicket> tickets = this.GetOrder(userId);

                var newOrder = new Order();
                newOrder = orders.ToList()[orders.ToList().Count - 1];

                foreach (var ticket in tickets)
                {
                    var ticket_ = new Ticket();
                    ticket_.Id = ticket.Id;
                    ticket_.OrderId = 0;
                    ticket_.UpdateTicket();
                }
            }
        }

        public void PurchaseOrder()
        {
            var currentUser = SingletonUser.GetInstance(new User());
            Int64 userId = currentUser.UserInfo.Id;

            IEnumerable<Order> orders = this._db.ReadByUserId(userId);
            List<Order> ordersList;

            if (null != orders && "оплачен" != orders.ToList()[orders.ToList().Count - 1].Status)
            {
                ordersList = this._db.ReadByUserId(userId).ToList();

                IEnumerable<OrderedTicket> tickets = this.GetOrder(userId);

                var newOrder = new Order();
                newOrder = orders.ToList()[orders.ToList().Count - 1];
                newOrder.Status = "оплачен";

                this._db.Update(newOrder);
            }
        }

        public decimal GetOrderPrice(Int64 userId)
        { 
            return 0;
        }

        public IEnumerable<Order> GetOrdersHistory()
        {
            return this._db.ReadByUserId(this.UserId);
        }

        public IEnumerable<OrderedTicket> GetOrderById()
        {
            return new List<OrderedTicket>();
        }
    }
}
