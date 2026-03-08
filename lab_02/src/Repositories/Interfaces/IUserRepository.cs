namespace BlitzFlug.Repositories
{
    public interface IUserRepository<T>
        where T : class
    {
        public IEnumerable<T> ReadAll();
        public T? ReadByEmail(string email);
        public void Create(T user);
        public T? Read(Int64 id);
        public void Update(T user);
        public void Delete(Int64 id);
        public void Save();
    }
}
