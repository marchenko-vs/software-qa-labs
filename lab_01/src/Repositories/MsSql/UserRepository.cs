using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace BlitzFlug.Repositories
{
    public class UserRepository : IUserRepository<User>
    {
        private readonly BlitzFlugContext _context;

        private string? _connectionString;
        private string? _connectionInfo;
        private string? _userInfo;

        public UserRepository()
        {
            this._connectionInfo = Startup.ConnectionString;
            var currentUser = SingletonUser.GetInstance();

            if (null == currentUser || null == currentUser.UserInfo)
                this._userInfo = Startup.CustomerData;
            else if ("customer" == currentUser.UserInfo.Role)
                this._userInfo = Startup.CustomerData;
            else if ("moderator" == currentUser.UserInfo.Role)
                this._userInfo = Startup.ModeratorData;
            else
                this._userInfo = Startup.AdminData;

            this._connectionString = this._connectionInfo + this._userInfo;
        }

        public UserRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public UserRepository(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public IEnumerable<User> ReadAll()
        {
            return _context.Users;
        }

        public void Delete(Int64 id)
        {
            User? item = _context.Users.Find(id);
            
            if (null != item)
                _context.Users.Remove(item);
        }

        public User? ReadByEmail(string email)
        {            
            return _context.Users.FirstOrDefault(p => p.Email == email);
        }

        public User? Read(Int64 id)
        {
            return _context.Users.Find(id);
        }

        public void Create(User user)
        {
            _context.Users.Add(user);
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
