using Azure;
using BlitzFlug.Data;
using BlitzFlug.Models;
using FluentAssertions.Common;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BlitzFlug.Repositories
{
    public class OrderRepository : IOrderRepository<Order>
    {
        private readonly BlitzFlugContext _context;

        private string _connectionString;
        private string _connectionInfo;
        private string _userInfo;

        public OrderRepository()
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

        public OrderRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public IEnumerable<Order> ReadByUserId(Int64 userId)
        {
            return _context.Orders.Where(p => p.UserId == userId);
        }

        public Order? ReadActiveByUserId(Int64 userId)
        {
            return _context.Orders.FirstOrDefault(p => p.UserId == userId && 
                                                       p.Status == "создан");
        }

        public void DeleteTicketFromOrder(Int64 ticketId)
        {
            _context.TicketsServices.Remove(new TicketService()
            {
                TicketId = ticketId
            });
        }

        public void Delete(Int64 orderId)
        {
            Order? item = _context.Orders.Find(orderId);

            if (null != item)
                _context.Orders.Remove(item);
        }

        public IEnumerable<OrderedTicket> GetTicketsByUserId(Int64 userId)
        {
            List<OrderedTicket> orders = new List<OrderedTicket>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand($"SELECT t.Id, f.PlaneId, f.DeparturePoint, f.ArrivalPoint, f.DepartureDateTime, " +
                    $"f.ArrivalDateTime, t.FlightId, t.OrderId, t.Row, t.Place, t.Class, t.Refund, " +
                    $"t.Price FROM Orders o JOIN Tickets t ON " +
                    $"t.OrderId = o.Id JOIN Flights f ON t.FlightId = f.Id WHERE o.UserId = @userId AND o.Status = 'создан'",
                    connection);

                command.Parameters.AddWithValue("userId", userId);

                var dataReader = command.ExecuteReader();

                orders = QueryHandler.GetList<OrderedTicket>(dataReader);
            }

            return orders;
        }

        public IEnumerable<OrderedTicket> GetTicketsByOrderId(Int64 orderId)
        {
            List<OrderedTicket> orders = new List<OrderedTicket>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand($"SELECT t.Id, f.PlaneId, f.DeparturePoint, f.ArrivalPoint, f.DepartureDateTime, " +
                    $"f.ArrivalDateTime, t.FlightId, t.OrderId, t.Row, t.Place, t.Class, t.Refund, " +
                    $"t.Price FROM Orders o JOIN Tickets t ON " +
                    $"t.OrderId = o.Id JOIN Flights f ON t.FlightId = f.Id WHERE o.Id = @orderId",
                    connection);

                command.Parameters.AddWithValue("orderId", orderId);

                var dataReader = command.ExecuteReader();

                orders = QueryHandler.GetList<OrderedTicket>(dataReader);
            }

            return orders;
        }

        public decimal GetOrderPrice(Int64 orderId)
        {
            decimal sum = 0.0M;

            using (SqlConnection connection = new SqlConnection(this._connectionString))
            {
                connection.Open();

                using (var cmd = new SqlCommand("dbo.GetOrderPrice", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 30;
                    SqlCommandBuilder.DeriveParameters(cmd);

                    cmd.Parameters["@orderId"].Value = orderId;

                    cmd.ExecuteNonQuery();

                    sum = (decimal)cmd.Parameters["@RETURN_VALUE"].Value;
                }
            }

            return sum;
        }

        public void Create(Int64 userId)
        {
            _context.Orders.Add(new Order() 
            { 
                UserId = userId, 
                Status = "создан" 
            });
        }

        public void Update(Order item)
        {
            _context.Orders.Update(item);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
