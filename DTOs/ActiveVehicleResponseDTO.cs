namespace ParkingLotSystem.DTOs;
public record ActiveVehicleResponseDTO{
    public int TicketId{get;init;} 
    public string LicensePlate{get;init;}=string.Empty; 
    public string VehicleType{get;init;}=string.Empty; 
    public int SpotNumber{get;init;} public int FloorNumber{get;init;} 
    public DateTime EntryTime{get;init;}
    
    }
