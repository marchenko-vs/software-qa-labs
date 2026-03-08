using BlitzFlug.Models;

namespace BlitzFlug.Repositories
{
    public interface ITicketRepository<T> 
        where T : class
    {
        public IEnumerable<T> ReadAll();
        public IEnumerable<T> ReadByClass(Int64 flightId, string className);
        public IEnumerable<T> ReadByFlightId(Int64 flightId);
        public void Create(T item);
        public T? Read(Int64 id);
        public void Update(T item);
        public void Delete(Int64 id);
        public void Save();
    }
}
