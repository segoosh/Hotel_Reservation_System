using Application.DTOs.HotelDtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _hotelService;

        public HotelsController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDto>>> GetAll()
        {
            var hotels = await _hotelService.GetAllHotelsAsync();
            return Ok(hotels);
        }

        [HttpGet("GetHotelById")]
        public async Task<ActionResult<HotelDto>> GetById(Guid id)
        {
            var hotel = await _hotelService.GetHotelByIdAsync(id);
            if (hotel == null)
            {
                return NotFound();
            }
                

            return Ok(hotel);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] HotelCreateDto dto)
        {
            var id = await _hotelService.CreateHotelAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("UpdateHotel")]
        public async Task<IActionResult> Update(Guid id, [FromBody] HotelUpdateDto dto)
        {
            await _hotelService.UpdateHotelAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("DeleteHotel")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _hotelService.DeleteHotelAsync(id);
            return NoContent();
        }
    }
}
