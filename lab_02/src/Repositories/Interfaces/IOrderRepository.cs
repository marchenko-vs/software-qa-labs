using BlitzFlug.Models;

namespace BlitzFlug.Repositories
{
    public interface IOrderRepository<T> 
        where T : class
    {
        public IEnumerable<T> ReadByUserId(Int64 userId);
        public T? ReadActiveByUserId(Int64 userId);
        public void DeleteTicketFromOrder(Int64 ticketId);
        public void Create(Int64 userId);
        public void Update(T item);
        public void Delete(Int64 orderId);
        public void Save();
    }
}
