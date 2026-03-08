using BlitzFlug.Data;
using BlitzFlug.Models;

namespace BlitzFlug.Repositories
{
    public abstract class RepositoryFactory
    {
        public abstract IUserRepository<User> CreateUserRepository(BlitzFlugContext context);
        public abstract IFlightRepository<Flight> CreateFlightRepository(BlitzFlugContext context);
        public abstract IPlaneRepository<Plane> CreatePlaneRepository(BlitzFlugContext context);
        public abstract IServiceRepository<Service> CreateServiceRepository(BlitzFlugContext context);
        public abstract ITicketRepository<Ticket> CreateTicketRepository(BlitzFlugContext context);
        public abstract IOrderRepository<Order> CreateOrderRepository(BlitzFlugContext context);
    }

    public class MsSqlRepositoryFactory : RepositoryFactory
    {
        public override FlightRepository CreateFlightRepository(BlitzFlugContext context)
        {
            return new FlightRepository(context);
        }

        public override PlaneRepository CreatePlaneRepository(BlitzFlugContext context)
        {
            return new PlaneRepository(context);
        }

        public override ServiceRepository CreateServiceRepository(BlitzFlugContext context)
        {
            return new ServiceRepository(context);
        }

        public override TicketRepository CreateTicketRepository(BlitzFlugContext context)
        {
            return new TicketRepository(context);
        }

        public override UserRepository CreateUserRepository(BlitzFlugContext context)
        {
            return new UserRepository(context);
        }

        public override OrderRepository CreateOrderRepository(BlitzFlugContext context)
        {
            return new OrderRepository(context);
        }
    }
}
