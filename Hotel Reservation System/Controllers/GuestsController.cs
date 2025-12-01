using Application.DTOs.GuestDtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    //http://localhost:5054/swagger/index.html

    public class GuestsController : ControllerBase
    {
        private readonly IGuestService _guestService;

        public GuestsController(IGuestService guestService)
        {
            _guestService = guestService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GuestDto>>> GetAll()
        {
            var guests = await _guestService.GetAllGuestsAsync();
            return Ok(guests);
        }

        [HttpGet("GetGuestById")]
        public async Task<ActionResult<GuestDto>> GetById(Guid id)
        {
            var guest = await _guestService.GetGuestByIdAsync(id);
            if (guest == null)
                return NotFound();

            return Ok(guest);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] GuestCreateDto dto)
        {
            var id = await _guestService.CreateGuestAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("UpdateGuest")]
        public async Task<IActionResult> Update(Guid id, [FromBody] GuestUpdateDto dto)
        {
            await _guestService.UpdateGuestAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("DeleteGuest")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _guestService.DeleteGuestAsync(id);
            return NoContent();
        }
    }

}
