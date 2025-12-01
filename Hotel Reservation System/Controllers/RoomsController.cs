using Application.DTOs.RoomDtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet("GetRoomById")]
        public async Task<ActionResult<RoomDto>> GetById(Guid id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
                return NotFound();
            return Ok(room);
        }

        [HttpGet("GetRoomsByHotel")]
        public async Task<ActionResult<IEnumerable<RoomDto>>> GetByHotel(Guid hotelId)
        {
            var rooms = await _roomService.GetRoomsByHotelAsync(hotelId);
            return Ok(rooms);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] RoomCreateDto dto)
        {
            var id = await _roomService.CreateRoomAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("UpdateRoom")]
        public async Task<IActionResult> Update(Guid id, [FromBody] RoomUpdateDto dto)
        {
            await _roomService.UpdateRoomAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("DeleteRoom")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _roomService.DeleteRoomAsync(id);
            return NoContent();
        }
    }

}
