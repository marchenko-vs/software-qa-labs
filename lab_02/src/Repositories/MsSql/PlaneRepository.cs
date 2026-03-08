using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.Data.SqlClient;

namespace BlitzFlug.Repositories
{
    public class PlaneRepository : IPlaneRepository<Plane>
    {
        private readonly BlitzFlugContext _context;

        public PlaneRepository(BlitzFlugContext context)
        {
            _context = context;
        }

        public IEnumerable<Plane> ReadAll()
        {
            return _context.Planes.ToList();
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
