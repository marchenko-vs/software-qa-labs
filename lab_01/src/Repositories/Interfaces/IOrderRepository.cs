using BlitzFlug.Models;

namespace BlitzFlug.Repositories
{
    public interface IOrderRepository<T> 
        where T : class
    {
        public IEnumerable<T> ReadByUserId(Int64 userId);
        public IEnumerable<OrderedTicket> GetTicketsByUserId(Int64 userId);
        public T? ReadActiveByUserId(Int64 userId);
        public IEnumerable<OrderedTicket> GetTicketsByOrderId(Int64 orderId);
        public void DeleteTicketFromOrder(Int64 ticketId);
        public decimal GetOrderPrice(Int64 orderId);
        public void Create(Int64 userId);
        public void Update(T item);
        public void Delete(Int64 orderId);
        public void Save();
    }
}
