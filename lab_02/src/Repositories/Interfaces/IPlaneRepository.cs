namespace BlitzFlug.Repositories
{
    public interface IPlaneRepository<T> 
        where T : class
    {
        public IEnumerable<T> ReadAll();
        public void Create(T item);
        public T? Read(Int64 id);
        public void Update(T item);
        public void Delete(Int64 id);
        public void Save();
    }
}
