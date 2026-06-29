using ParkingLotSystem.DTOs;
using ParkingLotSystem.Models;

namespace ParkingLotSystem.Mappers;

public static class ParkingMapper
{
    public static ParkingTicketResponseDTO ToTicketResponse(ParkingTicket t) => new()
    {
        TicketId = t.Id,
        LicensePlate = t.Vehicle.LicensePlate,
        VehicleType = t.Vehicle.GetType().Name,
        SpotNumber = t.ParkingSpot.SpotNumber,
        FloorNumber = t.ParkingSpot.Floor.FloorNumber,
        EntryTime = t.EntryTime,
        ExitTime = t.ExitTime,
        FeeType = t.FeeType,
        Fee = t.Fee,
        IsActive = t.IsActive
    };

    public static ActiveVehicleResponseDTO ToActiveVehicleResponse(ParkingTicket t) => new()
    {
        TicketId = t.Id,
        LicensePlate = t.Vehicle.LicensePlate,
        VehicleType = t.Vehicle.GetType().Name,
        SpotNumber = t.ParkingSpot.SpotNumber,
        FloorNumber = t.ParkingSpot.Floor.FloorNumber,
        EntryTime = t.EntryTime
    };

    public static ExitVehicleResponseDTO ToExitResponse(ParkingTicket t) => new()
    {
        TicketId = t.Id,
        LicensePlate = t.Vehicle.LicensePlate,
        EntryTime = t.EntryTime,
        ExitTime = t.ExitTime!.Value,
        FeeType = t.FeeType,
        Fee = t.Fee!.Value
    };
}