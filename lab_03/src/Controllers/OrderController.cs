using AirTickets.Models;
using AirTickets.Data;
using AirTickets.Services;
using Microsoft.AspNetCore.Mvc;
using AirTickets.Exceptions;
using AirTickets.Dto;
using Swashbuckle.AspNetCore.Annotations;
using DevExpress.Xpo.Helpers;
using AutoMapper;
using AirTickets.BlModels;

namespace AirTickets.Controllers
{
    [ApiController]
    [Tags("Orders")]
    public class OrderController : ControllerBase
    {
        private readonly ILogger<OrderController> _logger;
        private readonly BlitzFlugContext _context;
        private readonly MapperConfiguration _cfg;
        private readonly Mapper _mapper;

        public OrderController(ILogger<OrderController> logger, BlitzFlugContext context)
        {
            _logger = logger;
            _context = context;
            _cfg = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<OrderDto, BlOrder>();
                cfg.CreateMap<BlOrder, OrderDto>();
            });
            _mapper = new Mapper(_cfg);
        }

        [HttpGet]
        [Route("users/{userId}/orders/current")]
        [SwaggerResponse(404, "Order is not in database.")]
        public IActionResult Get(Int64 userId)
        {
            var orderService = new OrderService(_context);
            var order = orderService.GetActiveOrderByUserId(userId);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<OrderDto>(order));
        }

        [HttpGet]
        [Route("users/{userId}/orders")]
        public IActionResult GetAll(Int64 userId)
        {
            var orderService = new OrderService(_context);
            var orders = orderService.GetHistory(userId);

            return Ok(_mapper.Map<List<OrderDto>>(orders));
        }

        [HttpPost]
        [Route("users/{userId}/orders")]
        public IActionResult Post(Int64 userId)
        {
            var orderService = new OrderService(_context);

            try
            {
                var createdOrder = orderService.Create(userId);
                return Ok(_mapper.Map<OrderDto>(createdOrder));
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

        [HttpPatch]
        [Route("orders/{orderId}")]
        public IActionResult Patch(Int64 orderId, OrderDto orderDto)
        {
            orderDto.Id = orderId;
            var orderService = new OrderService(_context);

            try
            {
                var createdOrder = orderService.Change(_mapper.Map<BlOrder>(orderDto));
                return Ok(_mapper.Map<OrderDto>(createdOrder));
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
    }
}
