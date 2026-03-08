using BlitzFlug.Data;
using BlitzFlug.Repositories;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace BlitzFlug.Models
{
    public class Service
    {
        private IServiceRepository<Service> _db;

        [Key]
        public Int64 Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool EconomyClass { get; set; }
        public bool BusinessClass { get; set; }
        public bool FirstClass { get; set; }
        public List<Ticket> Tickets { get; set; } = new();

        public Service()
        {
            this.Name = string.Empty;

            var factory = new MsSqlRepositoryFactory();
            //this._db = factory.CreateServiceRepository(context);
        }

        public Service(BlitzFlugContext context)
        {
            this.Name = string.Empty;

            var factory = new MsSqlRepositoryFactory();
            this._db = factory.CreateServiceRepository(context);
        }

        public Service(IServiceRepository<Service> db)
        {
            _db = db;
        }

        public IEnumerable<Service> GetServicesByClass(string className)
        {
            IEnumerable<Service> services = new List<Service>();

            if ("эконом" == className)
                services = _db.ReadEconomyClass();
            else if ("первый" == className)
                services = _db.ReadFirstClass();
            else
                services = _db.ReadBusinessClass();

            return services;
        }

        public IEnumerable<Service> GetActiveServices(Int64 ticketId)
        {
            IEnumerable<Service> services = new List<Service>();
            
            return _db.ReadByTicketId(ticketId);
        }

        public void AddToTicket(Int64 ticketId, Int64 serviceId)
        {
            try
            {
                _db.AddToTicket(ticketId, serviceId);
                _db.Save();
            }
            catch (Exception)
            {
                throw new Exception("Данная услуга уже выбрана для текущего билета");
            }
        }

        public void RemoveFromTicket(Int64 ticketId, Int64 serviceId)
        {
            _db.DeleteFromTicket(ticketId, serviceId);
            _db.Save();
        }
    }
}
