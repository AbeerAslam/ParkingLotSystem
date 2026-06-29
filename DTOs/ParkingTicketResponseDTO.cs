namespace ParkingLotSystem.DTOs;
public record ParkingTicketResponseDTO{
    public int TicketId{get;init;} 
    public string LicensePlate{get;init;}=string.Empty; 
    public string VehicleType{get;init;}=string.Empty; 
    public int SpotNumber{get;init;} 
    public int FloorNumber{get;init;} 
    public DateTime EntryTime{get;init;} 
    public DateTime? ExitTime{get;init;} 
    public string FeeType{get;init;}=string.Empty; 
    public decimal? Fee{get;init;} 
    public bool IsActive{get;init;}
}
