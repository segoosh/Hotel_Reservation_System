using Application.DTOs.ReservationDtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationsController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpGet("GetReservationById")]
        public async Task<ActionResult<ReservationDto>> GetById(Guid id)
        {
            var reservation = await _reservationService.GetReservationByIdAsync(id);
            if (reservation == null) return NotFound();
            return Ok(reservation);
        }

        [HttpGet("GetReservationsByGuest")]
        public async Task<ActionResult<IEnumerable<ReservationDto>>> GetByGuest(Guid guestId)
        {
            var reservations = await _reservationService.GetReservationsByGuestAsync(guestId);
            return Ok(reservations);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ReservationCreateDto dto)
        {
            var id = await _reservationService.CreateReservationAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("CancelReservation")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            await _reservationService.CancelReservationAsync(id);
            return NoContent();
        }
    }

}
