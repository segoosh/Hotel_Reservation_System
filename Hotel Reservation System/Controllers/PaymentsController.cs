using Application.DTOs.PaymentDtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet("GetPaymentById")]
        public async Task<ActionResult<PaymentDto>> GetById(Guid id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);
            if (payment == null) return NotFound();
            return Ok(payment);
        }

        [HttpGet("GetPaymentsByReservation")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetByReservation(Guid reservationId)
        {
            var payments = await _paymentService.GetPaymentsByReservationAsync(reservationId);
            return Ok(payments);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] PaymentCreateDto dto)
        {
            var id = await _paymentService.CreatePaymentAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("CompletePayment")]
        public async Task<IActionResult> Complete(Guid id)
        {
            await _paymentService.CompletePaymentAsync(id);
            return NoContent();
        }
    }

}
