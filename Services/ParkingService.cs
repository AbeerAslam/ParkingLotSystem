using Microsoft.EntityFrameworkCore;
using ParkingLotSystem.Database;
using ParkingLotSystem.DTOs;
using ParkingLotSystem.Exceptions;
using ParkingLotSystem.Mappers;
using ParkingLotSystem.Models;
using ParkingLotSystem.Services.Interfaces;

namespace ParkingLotSystem.Services;

public class ParkingService : IParkingService
{
    private readonly AppDbContext _db;
    private readonly IEnumerable<IFeeStrategy> _feeStrategies;

    public ParkingService(AppDbContext db, IEnumerable<IFeeStrategy> feeStrategies)
    {
        _db = db;
        _feeStrategies = feeStrategies;
    }

    public async Task<ParkingTicketResponseDTO> ParkAsync(ParkVehicleRequestDTO dto)
    {
        var vehicle = CreateVehicle(dto.VehicleType, dto.LicensePlate);
        var strategy = GetFeeStrategy(dto.FeeType);

        var spots = await _db.ParkingSpots
            .Include(s => s.Floor)
            .Where(s => !s.IsOccupied)
            .ToListAsync();

        var spot = spots.FirstOrDefault(s => s.CanFit(vehicle));
        if (spot == null) throw new NoAvailableSpotException();

        spot.Occupy();

        var ticket = new ParkingTicket
        {
            Vehicle = vehicle,
            ParkingSpot = spot,
            EntryTime = DateTime.UtcNow,
            FeeType = strategy.Name
        };

        _db.Vehicles.Add(vehicle);
        _db.ParkingTickets.Add(ticket);
        await _db.SaveChangesAsync();

        var created = await _db.ParkingTickets
            .Include(t => t.Vehicle)
            .Include(t => t.ParkingSpot)
                .ThenInclude(s => s.Floor)
            .AsNoTracking()
            .FirstAsync(t => t.Id == ticket.Id);

        return ParkingMapper.ToTicketResponse(created);
    }

    public async Task<ExitVehicleResponseDTO> ExitAsync(int ticketId)
    {
        var ticket = await _db.ParkingTickets
            .Include(t => t.Vehicle)
            .Include(t => t.ParkingSpot)
                .ThenInclude(s => s.Floor)
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null) throw new TicketNotFoundException(ticketId);
        if (!ticket.IsActive) throw new TicketAlreadyClosedException(ticketId);

        var exit = DateTime.UtcNow;
        var strategy = GetFeeStrategy(ticket.FeeType);

        ticket.ExitTime = exit;
        ticket.Fee = strategy.CalculateFee(ticket.EntryTime, exit);
        ticket.ParkingSpot.Free();

        await _db.SaveChangesAsync();

        return ParkingMapper.ToExitResponse(ticket);
    }

    public async Task<List<ActiveVehicleResponseDTO>> GetActiveVehiclesAsync()
    {
        var tickets = await _db.ParkingTickets
            .Include(t => t.Vehicle)
            .Include(t => t.ParkingSpot)
                .ThenInclude(s => s.Floor)
            .AsNoTracking()
            .Where(t => t.ExitTime == null)
            .ToListAsync();

        return tickets.Select(ParkingMapper.ToActiveVehicleResponse).ToList();
    }

    public async Task<ParkingTicketResponseDTO> GetTicketByIdAsync(int ticketId)
    {
        var ticket = await _db.ParkingTickets
            .Include(t => t.Vehicle)
            .Include(t => t.ParkingSpot)
                .ThenInclude(s => s.Floor)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null) throw new TicketNotFoundException(ticketId);

        return ParkingMapper.ToTicketResponse(ticket);
    }

    private static Vehicle CreateVehicle(string type, string plate)
    {
        Vehicle v = type.Trim().ToLower() switch
        {
            "motorcycle" => new Motorcycle(),
            "car"        => new Car(),
            "truck"      => new Truck(),
            _            => throw new InvalidVehicleTypeException(type)
        };

        v.LicensePlate = plate;
        return v;
    }

    private IFeeStrategy GetFeeStrategy(string type)
    {
        var s = _feeStrategies.FirstOrDefault(x => x.Name.Equals(type, StringComparison.OrdinalIgnoreCase));
        if (s == null) throw new InvalidFeeTypeException(type);
        return s;
    }
}