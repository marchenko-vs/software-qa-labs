using BlitzFlug.Data;
using BlitzFlug.Repositories;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BlitzFlug.Models
{
    public class Flight
    {
        private readonly IFlightRepository<Flight> _db;

        public Int64 Id { get; set; }
        public Int64 PlaneId { get; set; }
        public string DeparturePoint { get; set; }
        public string ArrivalPoint { get; set; }
        public DateTime DepartureDateTime { get; set; }
        public DateTime ArrivalDateTime { get; set; }
        public Plane Plane { get; set; }
        public List<Ticket> Tickets { get; set; } = new();

        public Flight()
        {
            this.DeparturePoint = string.Empty;
            this.ArrivalPoint = string.Empty;

            var factory = new MsSqlRepositoryFactory();
            //this._db = factory.CreateFlightRepository();
        }

        public Flight(IFlightRepository<Flight> db)
        {
            this.DeparturePoint = string.Empty;
            this.ArrivalPoint = string.Empty;

            this._db = db;
        }

        public Flight(BlitzFlugContext context)
        {
            _db = new FlightRepository(context);
        }

        public IEnumerable<Flight> GetAllFlights()
        {
            return _db.ReadAll();
        }

        public IEnumerable<string> GetUniquePoints()
        {
            SortedSet<string> set = new SortedSet<string>();
            IEnumerable<Flight> flights = _db.ReadAll();

            foreach (var flight in flights)
            {
                set.Add(flight.DeparturePoint);
                set.Add(flight.ArrivalPoint);
            }

            return set.ToList();
        }

        public IEnumerable<Flight> GetFlights()
        {
            return _db.ReadWithFilters(this.DeparturePoint, this.ArrivalPoint, 
                                  this.DepartureDateTime);            
        }

        public Flight? GetById()
        {
            return _db.Read(this.Id);
        }

        public void InsertFlight()
        {
            _db.Create(this);
            _db.Save();
        }

        public void DeleteFlight()
        {
            _db.Delete(this.Id);
            _db.Save();
        }
    }
}
