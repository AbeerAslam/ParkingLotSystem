namespace ParkingLotSystem.DTOs;
public record ExitVehicleResponseDTO{
    public int TicketId{get;init;} 
    public string LicensePlate{get;init;}=string.Empty; 
    public DateTime EntryTime{get;init;} 
    public DateTime ExitTime{get;init;} 
    public string FeeType{get;init;}=string.Empty; 
    public decimal Fee{get;init;}
}
