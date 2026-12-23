using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using Entities;
using AutoMapper;
using DTOs;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        IOrderService _orderService;
        ILogger<OrdersController> _logger;
        IMapper _mapper;
        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger,IMapper mapper)
        {
            _orderService = orderService;
            _logger = logger;
            _mapper = mapper;
        }
        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponseDTO>> Get(int id)
        {
            Order order = await _orderService.GetOrder(id);
            if (order == null)
            {
                return NotFound();
            }
            OrderResponseDTO orderResponseDTO = _mapper.Map<OrderResponseDTO>(order);
            return Ok(orderResponseDTO);
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] OrderRequestDTO orderRequestDTO)
        {
            Order order = _mapper.Map<OrderRequestDTO, Order>(orderRequestDTO);
            try{
                order = await _orderService.AddOrder(order);
            if (order == null)
                return BadRequest();
            OrderResponseDTO orderResponseDTO = _mapper.Map<Order, OrderResponseDTO>(order);
            _logger.LogInformation($"Added order number: {order.Id}, by user number: {order.UserId} ");
            return CreatedAtAction(nameof(Get), new { id = orderResponseDTO.Id }, orderResponseDTO);
            }
            catch (Exception ex){
                return NotFound();
            }
        }
        
    }
}
