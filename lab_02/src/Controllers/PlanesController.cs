using BlitzFlug.Data;
using BlitzFlug.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlitzFlug.Controllers
{
    public class PlanesController : Controller
    {
        private readonly BlitzFlugContext _context;

        public PlanesController(BlitzFlugContext context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            var plane = new Plane(_context);
            List<Plane> planes = plane.GetAllPlanes().ToList();

            return View(planes);
        }

        public IActionResult GetPlane(Plane plane) 
        {
            return View(plane.GetPlaneById());
        }

        public IActionResult GetPlaneOrder(OrderedTicket orderedTicket)
        {
            var plane = new Plane(_context);
            plane.Id = orderedTicket.Id;

            return RedirectToAction("GetPlane", plane);
        }
    }
}
