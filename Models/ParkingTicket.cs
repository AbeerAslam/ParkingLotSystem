namespace ParkingLotSystem.Models;
public class ParkingTicket{
    public int Id{get;set;}
    public int VehicleId{get;set;}
    public Vehicle Vehicle{get;set;}=null!;
    public int ParkingSpotId{get;set;}
    public ParkingSpot ParkingSpot{get;set;}=null!;
    public DateTime EntryTime{get;set;}
    public DateTime? ExitTime{get;set;}
    public string FeeType{get;set;}="Hourly";
    public decimal? Fee{get;set;}
    public bool IsActive=>ExitTime==null;
}
