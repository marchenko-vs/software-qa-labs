using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlitzFlug.Controllers
{
    public class ServicesController : Controller
    {
        private readonly BlitzFlugContext _context;

        public ServicesController(BlitzFlugContext context)
        {
            _context = context;
        }

        public IActionResult Index(Ticket ticket)
        {
            var service = new Service(_context);
            List<Service> services = service.GetServicesByClass(ticket.Class).ToList();

            ViewData["TicketId"] = ticket.Id;
            
            return View(services);
        }

        public IActionResult AddService(Int64 ticketId, Int64 serviceId)
        {
            var service = new Service(_context);
            var ticket = new Ticket(_context) { Id = ticketId };

            try
            {
                service.AddToTicket(ticketId, serviceId);
            }
            catch (Exception) 
            {
                TempData["Warning"] = "Услуга уже добавлена";
            }

            return RedirectToAction("Index", ticket.GetTicketById());
        }

        public IActionResult ActiveServices(Ticket ticket)
        {
            var service = new Service(_context);

            ViewData["ticketId"] = ticket.Id;

            return View(service.GetActiveServices(ticket.Id).ToList());
        }

        public IActionResult PurchasedServices(Ticket ticket)
        {
            var service = new Service(_context);

            ViewData["ticketId"] = ticket.Id;

            return View(service.GetActiveServices(ticket.Id).ToList());
        }

        public IActionResult DeleteFromTicket(Int64 ticketId, Int64 serviceId)
        {
            var service = new Service(_context);
            service.RemoveFromTicket(ticketId, serviceId);

            return RedirectToAction("Index", "Orders");
        }
    }
}
