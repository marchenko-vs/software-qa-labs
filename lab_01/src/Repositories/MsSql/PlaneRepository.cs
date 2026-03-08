using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.Data.SqlClient;

namespace BlitzFlug.Repositories
{
    public class PlaneRepository : IPlaneRepository<Plane>
    {
        private readonly BlitzFlugContext _context;

        private string _connectionString;
        private string _connectionInfo;
        private string _userInfo;

        public PlaneRepository()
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

        public PlaneRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public PlaneRepository(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public IEnumerable<Plane> ReadAll()
        {
            return _context.Planes;
        }

        public Plane? Read(Int64 id)
        {
            return _context.Planes.Find(id);
        }

        public void Delete(Int64 id)
        {
            Plane? item = _context.Planes.Find(id);

            if (null != item)
                _context.Planes.Remove(item);
        }

        public void Create(Plane plane)
        {
            _context.Planes.Add(plane);
        }

        public void Update(Plane plane)
        {
            _context.Planes.Update(plane);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
