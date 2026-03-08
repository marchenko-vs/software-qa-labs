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

        public OrderRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public IEnumerable<Order> ReadByUserId(Int64 userId)
        {
            return _context.Orders.Where(p => p.UserId == userId).ToList();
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
