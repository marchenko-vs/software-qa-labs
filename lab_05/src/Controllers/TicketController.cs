using AirTickets.Models;
using AirTickets.Dto;
using AirTickets.Services;
using AirTickets.Data;
using Microsoft.AspNetCore.Mvc;
using AirTickets.Exceptions;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using AutoMapper;
using AirTickets.BlModels;

namespace AirTickets.Controllers
{
    [ApiController]
    [Tags("Tickets")]
    public class TicketController : ControllerBase
    {
        private readonly ILogger<TicketController> _logger;
        private readonly BlitzFlugContext _context;
        private readonly MapperConfiguration _cfg;
        private readonly Mapper _mapper;

        public TicketController(ILogger<TicketController> logger, BlitzFlugContext context)
        {
            _logger = logger;
            _context = context;
            _cfg = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<TicketDto, BlTicket>();
                cfg.CreateMap<BlTicket, TicketDto>();
            });
            _mapper = new Mapper(_cfg);
        }

        [HttpGet]
        [Route("flights/{flightId}/tickets")]
        public IActionResult GetByFlight(Int64 flightId)
        {
            var ticketService = new TicketService(_context);
            var tickets = ticketService.GetByFlightId(flightId);

            _logger.LogInformation($"[{DateTime.UtcNow.ToLongTimeString()}] Selected tickets " +
                $"for flight {flightId} from database.");

            return Ok(_mapper.Map<List<TicketDto>>(tickets));
        }

        [HttpPost]
        [Route("tickets")]
        [SwaggerResponse(400, "Incorrect input data.")]
        public IActionResult Post(TicketDto ticketDto)
        {
            var ticketService = new TicketService(_context);

            try
            {
                var createdTicket = ticketService.Create(_mapper.Map<BlTicket>(ticketDto));
                return Ok(_mapper.Map<TicketDto>(createdTicket));
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

        [HttpPatch]
        [Route("orders/{orderId}/tickets/{ticketId}")]
        [SwaggerResponse(400, "Incorrect input data.")]
        public IActionResult TicketToOrder(Int64 orderId, Int64 ticketId)
        {
            var ticketService = new TicketService(_context);

            try
            {
                var createdTicket = ticketService.AddToOrder(orderId, ticketId);
                return Ok(_mapper.Map<TicketDto>(createdTicket));
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

        [HttpPatch]
        [Route("tickets/{ticketId}")]
        [SwaggerResponse(400, "Incorrect input data.")]
        [SwaggerResponse(404, "Ticket is not in database.")]
        public IActionResult Patch(Int64 ticketId, TicketDto ticketDto)
        {
            ticketDto.Id = ticketId;
            var ticketService = new TicketService(_context);

            try
            {
                var createdTicket = ticketService.Update(_mapper.Map<BlTicket>(ticketDto));
                return Ok(_mapper.Map<TicketDto>(createdTicket));
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

        [HttpDelete]
        [Route("tickets/{ticketId}")]
        public IActionResult Delete(Int64 ticketId)
        {
            var ticketService = new TicketService(_context);
            ticketService.Delete(ticketId);

            return Ok();
        }
    }
}
