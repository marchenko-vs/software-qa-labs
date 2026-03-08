using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BlitzFlug.Repositories
{
    public class ServiceRepository : IServiceRepository<Service>
    {
        private readonly BlitzFlugContext _context;

        private string _connectionString;
        private string _connectionInfo;
        private string _userInfo;

        public ServiceRepository()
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

        public ServiceRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public IEnumerable<Service> ReadAll()
        {
            return _context.Services;
        }

        public void AddToTicket(Int64 ticketId, Int64 serviceId)
        {
            _context.TicketsServices.Add(new TicketService()
            {
                TicketId = ticketId,
                ServiceId = serviceId
            });
        }

        public void DeleteFromTicket(Int64 ticketId, Int64 serviceId)
        {
            _context.TicketsServices.Remove(new TicketService()
            {
                TicketId = ticketId,
                ServiceId = serviceId
            });
        }

        public IEnumerable<Service> ReadBusinessClass()
        {
            return _context.Services.Where(service => service.BusinessClass == true);
        }

        public IEnumerable<Service> ReadEconomyClass()
        {
            return _context.Services.Where(service => service.EconomyClass == true);
        }

        public IEnumerable<Service> ReadFirstClass()
        {
            return _context.Services.Where(service => service.FirstClass == true);
        }

        public IEnumerable<Service> ReadByTicketId(Int64 ticketId)
        {
            return _context.Tickets
                    .Where(t => t.Id == ticketId)
                    .SelectMany(s => s.Services);
        }

        public void Create(Service item)
        {
            _context.Services.Add(item);
        }

        public Service? Read(Int64 id)
        {
            return _context.Services.Find(id);
        }

        public void Update(Service item)
        {
            _context.Services.Update(item);
        }

        public void Delete(Int64 id)
        {
            Service? item = _context.Services.Find(id);

            if (null != item)
                _context.Services.Remove(item);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
