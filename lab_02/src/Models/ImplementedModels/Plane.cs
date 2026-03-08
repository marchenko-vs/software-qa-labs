using BlitzFlug.Data;
using BlitzFlug.Repositories;
using NUnit.Framework;
using System.ComponentModel.DataAnnotations;

namespace BlitzFlug.Models
{
    public class Plane
    {
        private readonly IPlaneRepository<Plane> _db;

        [Key]
        public Int64 Id { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public int EconomyClassNum{ get; set; }
        public int BusinessClassNum { get; set; }
        public int FirstClassNum { get; set; }
        public List<Flight> Flights { get; set; } = new();

        public Plane()
        {
            this.Manufacturer = string.Empty;
            this.Model = string.Empty;

            var factory = new MsSqlRepositoryFactory();
            //this._db = factory.CreatePlaneRepository();
        }

        public Plane(IPlaneRepository<Plane> db)
        {
            _db = db;
        }

        public Plane(BlitzFlugContext context)
        {
            _db = new PlaneRepository(context);
        }

        public IEnumerable<Plane> GetAllPlanes()
        {
            return _db.ReadAll();
        }

        public Plane? GetPlaneById()
        {
            return _db.Read(this.Id);
        }

        public void Create()
        {
            _db.Create(this);
            _db.Save();
        }
    }
}
