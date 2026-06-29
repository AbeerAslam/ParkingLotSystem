using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingLotSystem.DTOs;
using ParkingLotSystem.Services.Interfaces;

namespace ParkingLotSystem.Controllers;

[ApiController]
[Route("api/parking")]
public class ParkingController : ControllerBase
{
    private readonly IParkingService _parkingService;

    public ParkingController(IParkingService parkingService)
    {
        _parkingService = parkingService;
    }

    [Authorize]
    [HttpPost("park")]
    public async Task<IActionResult> Park(ParkVehicleRequestDTO dto)
    {
        var ticket = await _parkingService.ParkAsync(dto);
        return CreatedAtAction(nameof(GetTicket), new { ticketId = ticket.TicketId }, ticket);
    }

    [Authorize]
    [HttpPut("exit/{ticketId}")]
    public async Task<IActionResult> Exit(int ticketId) =>
        Ok(await _parkingService.ExitAsync(ticketId));

    [HttpGet("active")]
    public async Task<IActionResult> GetActive() =>
        Ok(await _parkingService.GetActiveVehiclesAsync());

    [HttpGet("ticket/{ticketId}")]
    public async Task<IActionResult> GetTicket(int ticketId) =>
        Ok(await _parkingService.GetTicketByIdAsync(ticketId));
}