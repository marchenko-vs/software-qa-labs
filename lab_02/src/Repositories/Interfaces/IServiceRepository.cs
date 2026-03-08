using BlitzFlug.Models;
using System.Collections;

namespace BlitzFlug.Repositories
{
    public interface IServiceRepository<T>
        where T : class
    {
        public IEnumerable<Service> ReadAll();
        public IEnumerable<T> ReadEconomyClass();
        public IEnumerable<T> ReadBusinessClass();
        public IEnumerable<T> ReadFirstClass();
        public IEnumerable<T> ReadByTicketId(Int64 ticketId);
        public void AddToTicket(Int64 ticketId, Int64 serviceId);
        public void DeleteFromTicket(Int64 ticketId, Int64 serviceId);
        public void Create(T item);
        public Service? Read(Int64 id);
        public void Update(T item);
        public void Delete(Int64 id);
        public void Save();
    }
}
